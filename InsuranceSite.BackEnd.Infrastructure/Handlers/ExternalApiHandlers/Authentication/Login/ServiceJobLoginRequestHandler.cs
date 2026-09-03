using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Login;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.Login;

using InsuranceSite.BackEnd.Infrastructure.Handlers.ExternalApiHandlers.Base;

using InsuranceSite.BackEnd.Common.Messages;
using InsuranceSite.BackEnd.Common.Routes;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;


namespace InsuranceSite.BackEnd.Infrastructure.Handlers.ExternalApiHandlers.Authentication.Login
{
    public class ServiceJobLoginRequestHandler(
        IEitHttpClientFactory httpClient,
        IConfiguration configuration,
        IServiceProvider serviceProvider)
        : BaseExternalApiRequestHandler<ServiceJobLoginRequest, ServiceJobLoginResponse>(configuration, httpClient, serviceProvider)
    {
        protected override async Task<ServiceJobLoginResponse> ProcessRequest(ServiceJobLoginRequest request, CancellationToken cancellationToken)
        {
            var baseUrl = (ApiManagerUrl);
            var url = baseUrl + ApiManagerRoutes.LoginRoute;

            var username = Configuration["credentials:serviceJob:username"];
            var password = Configuration["credentials:serviceJob:password"];
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
                throw new InvalidOperationException("credentials:serviceJob:username / credentials:serviceJob:password are not configured");

            using var httpRequestMessage = new HttpRequestMessage(HttpMethod.Post, url);
            httpRequestMessage.Headers.TryAddWithoutValidation("username", username);
            httpRequestMessage.Headers.TryAddWithoutValidation("password", password);

            using var response = await HttpClient.SendAsync(httpRequestMessage, cancellationToken).ConfigureAwait(false);

            if (!response.IsSuccessStatusCode)
            {
                var responseBody = await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);
                HandleHttpError(response.StatusCode, responseBody);
            }

            var authTokenHeader = response.Headers.TryGetValues("authenticationToken", out var values)
                ? values.FirstOrDefault()
                : null;

            if (string.IsNullOrWhiteSpace(authTokenHeader))
                throw new BadHttpRequestException(CommonMessages.SomethingWasWrongDuringLoginProcess);

            return new ServiceJobLoginResponse { AuthenticationToken = authTokenHeader };
        }
    }
}
