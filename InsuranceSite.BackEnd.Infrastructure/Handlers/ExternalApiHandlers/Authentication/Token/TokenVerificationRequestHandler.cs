using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Token;
using System.Text;
using System.Globalization;

using InsuranceSite.BackEnd.Infrastructure.Handlers.ExternalApiHandlers.Base;

using InsuranceSite.BackEnd.Common.Routes;
using Microsoft.Extensions.Configuration;
using System.Net.Http.Json;

namespace InsuranceSite.BackEnd.Infrastructure.Handlers.ExternalApiHandlers.Authentication.Token
{
    public class TokenVerificationRequestHandler(IEitHttpClientFactory httpClientFactory, IConfiguration configuration, IServiceProvider serviceProvider)
        : BaseExternalApiRequestHandler<TokenVerificationRequest>(configuration, httpClientFactory, serviceProvider)
    {
        private static readonly CompositeFormat TokenVerificationRouteCompositeFormat = CompositeFormat.Parse(ApiManagerRoutes.TokenVerificationRoute);
        protected override async Task ProcessRequest(TokenVerificationRequest request, CancellationToken cancellationToken)
        {
            var baseUrl = (ApiManagerUrl);
            var url = string.Format(CultureInfo.InvariantCulture, TokenVerificationRouteCompositeFormat, baseUrl);

            using var response = await HttpClient.PostAsJsonAsync(url, request, cancellationToken).ConfigureAwait(false);
            var responseBody = await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);
            if (!response.IsSuccessStatusCode)
            {
                HandleHttpError(response.StatusCode, responseBody);
            }
        }
    }
}