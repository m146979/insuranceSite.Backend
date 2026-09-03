using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Login;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.Login;

using InsuranceSite.BackEnd.Infrastructure.Handlers.ExternalApiHandlers.Base;

using InsuranceSite.BackEnd.Common.Messages;
using InsuranceSite.BackEnd.Common.Routes;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace InsuranceSite.BackEnd.Infrastructure.Handlers.ExternalApiHandlers.Authentication.Login
{
    public class LoginRequestHandler : BaseExternalApiRequestHandler<LoginRequest, LoginResponse>
    {
        private static readonly JsonSerializerOptions s_jsonOptions = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
        };
        private readonly IHttpContextAccessor _httpContextAccessor;

        public LoginRequestHandler(
            IEitHttpClientFactory httpClientFactory,
            IConfiguration configuration,
            IServiceProvider serviceProvider,
            IHttpContextAccessor httpContextAccessor)
            : base(configuration, httpClientFactory, serviceProvider)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        protected override Task<LoginResponse> ProcessRequest(LoginRequest request, CancellationToken cancellationToken)
        {
            ArgumentNullException.ThrowIfNull(request);
            return ProcessRequestAsync(request, cancellationToken);
        }

        private async Task<LoginResponse> ProcessRequestAsync(LoginRequest request, CancellationToken cancellationToken)
        {
            var baseUrl = (ApiManagerUrl);
            var url = baseUrl + ApiManagerRoutes.LoginRoute;

            // Password is sent as an HTTP header to the upstream EIT server.
            // HTTP headers only accept ASCII — reject early with a clear message.
            if (!string.IsNullOrEmpty(request.Password) && request.Password.Any(c => c > 127))
                throw new BadHttpRequestException("کلمه عبور فقط باید شامل کاراکترهای مجاز ASCII باشد");

            using var httpRequest = new HttpRequestMessage(HttpMethod.Post, url);
            httpRequest.Headers.TryAddWithoutValidation("username", request.Username);
            httpRequest.Headers.TryAddWithoutValidation("password", request.Password);
            httpRequest.Headers.TryAddWithoutValidation("apptoken", request.AppToken);
            AddLoginHeaders(httpRequest, request);

            using var response = await HttpClient.SendAsync(httpRequest, cancellationToken).ConfigureAwait(false);
            var responseContent = await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);
            if (string.IsNullOrWhiteSpace(responseContent))
                return null!;

            var jsonOptions = s_jsonOptions;

            var loginResponse = JsonSerializer.Deserialize<LoginResponse>(responseContent, jsonOptions);

            if (response.IsSuccessStatusCode)
            {
                var authTokenHeader = response.Headers.TryGetValues("authenticationToken", out var values)
                    ? values.FirstOrDefault()
                    : null;

                if (!string.IsNullOrWhiteSpace(authTokenHeader))
                {
                    loginResponse!.AuthenticationToken = authTokenHeader;
                }
                else
                {
                    throw new BadHttpRequestException(CommonMessages.SomethingWasWrongDuringLoginProcess);
                }
            }
            else
            {
                HandleHttpError(response.StatusCode, responseContent);
            }

            return loginResponse!;
        }

        private void AddLoginHeaders(HttpRequestMessage httpRequest, LoginRequest request)
        {
            var httpContext = _httpContextAccessor.HttpContext;

            var endUserIP = !string.IsNullOrWhiteSpace(request.EndUserIP)
                ? request.EndUserIP
                : GetClientIPAddress(httpContext);

            if (!string.IsNullOrWhiteSpace(endUserIP))
                TryAddHeader(httpRequest, "EndUserIP", endUserIP);

            var userAgentHeader = httpContext?.Request?.Headers.UserAgent;
            var userAgent = !string.IsNullOrWhiteSpace(request.UserAgent)
                ? request.UserAgent
                : (string?)userAgentHeader;

            if (!string.IsNullOrWhiteSpace(userAgent))
                TryAddHeader(httpRequest, "User-Agent", userAgent);

            var endUserAgent = !string.IsNullOrWhiteSpace(request.EndUserAgent)
                ? request.EndUserAgent
                : userAgent;

            if (!string.IsNullOrWhiteSpace(endUserAgent))
                TryAddHeader(httpRequest, "endUserAgent", endUserAgent);
        }

        private static void TryAddHeader(HttpRequestMessage httpRequest, string headerName, string headerValue)
        {
            httpRequest.Headers.Remove(headerName);
            httpRequest.Headers.TryAddWithoutValidation(headerName, headerValue);
        }

        private static string? GetClientIPAddress(HttpContext? httpContext)
        {
            if (httpContext == null)
                return null;

            // Trusted-proxy aware: ignores client-supplied X-Forwarded-For unless the direct
            // peer is a configured reverse proxy (see Security:KnownProxies).
            return InsuranceSite.BackEnd.Common.Utilities.Web.ClientIpResolver.ResolveString(httpContext);
        }
    }
}