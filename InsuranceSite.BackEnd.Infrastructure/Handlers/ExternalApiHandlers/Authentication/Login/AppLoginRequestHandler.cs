using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Login;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.Login;

using InsuranceSite.BackEnd.Infrastructure.Handlers.ExternalApiHandlers.Base;

using InsuranceSite.BackEnd.Common.Messages;
using InsuranceSite.BackEnd.Common.Routes;
using InsuranceSite.BackEnd.Common.Utilities.Converters;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;


namespace InsuranceSite.BackEnd.Infrastructure.Handlers.ExternalApiHandlers.Authentication.Login
{
    public class AppLoginRequestHandler(
        IEitHttpClientFactory httpClient,
        IConfiguration configuration,
        IServiceProvider serviceProvider)
        : BaseExternalApiRequestHandler<AppLoginRequest, AppLoginResponse>(configuration, httpClient, serviceProvider)
    {
        protected override Task<AppLoginResponse> ProcessRequest(AppLoginRequest request, CancellationToken cancellationToken)
        {
            ArgumentNullException.ThrowIfNull(request);
            var baseUrl = (ApiManagerUrl);
            var url = baseUrl + ApiManagerRoutes.GetAppTokenRoute;

            var appname = Configuration["credentials:app:appname"];
            var secret = Configuration["credentials:app:secret"];
            if (string.IsNullOrEmpty(appname) || string.IsNullOrEmpty(secret))
                throw new InvalidOperationException("credentials:app:appname / credentials:app:secret are not configured");

            // Backward compatibility: values that came from appsettings may be AES-encrypted
            // hex; plaintext secrets (e.g. from local config) pass through as-is.
            if (!secret.StartsWith("env:", StringComparison.OrdinalIgnoreCase)
                && secret.Contains(':'))
            {
                try { secret = EncryptionTools.DecryptData(secret); }
                catch { /* already plaintext */ }
            }

            return ProcessRequestAsync(url, appname, secret, cancellationToken);
        }

        private async Task<AppLoginResponse> ProcessRequestAsync(string url, string appname, string secret, CancellationToken cancellationToken)
        {
            using var httpRequestMessage = new HttpRequestMessage(HttpMethod.Post, url);
            httpRequestMessage.Headers.TryAddWithoutValidation("appname", appname);
            httpRequestMessage.Headers.TryAddWithoutValidation("secret", secret);

            using var response = await HttpClient.SendAsync(httpRequestMessage, cancellationToken).ConfigureAwait(false);

            var loginResponse = new AppLoginResponse();

            if (response.IsSuccessStatusCode)
            {
                var appTokenHeader = response.Headers.TryGetValues("appToken", out var values)
                    ? values.FirstOrDefault()
                    : null;

                if (appTokenHeader != null)
                {
                    loginResponse.AppToken = appTokenHeader;
                }
                else
                {
                    throw new BadHttpRequestException(HttpErrorMessages.BadRequest);
                }
            }
            else
            {
                var responseBody = await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);
                HandleHttpError(response.StatusCode, responseBody);
            }

            return loginResponse;
        }
    }
}