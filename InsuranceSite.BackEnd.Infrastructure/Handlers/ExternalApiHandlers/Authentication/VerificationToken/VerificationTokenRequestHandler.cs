using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Authentication.VerificationToken;
using System.Text;
using System.Globalization;
using InsuranceSite.BackEnd.Infrastructure.Handlers.ExternalApiHandlers.Base;
using InsuranceSite.BackEnd.Common.Routes;
using Microsoft.Extensions.Configuration;

namespace InsuranceSite.BackEnd.Infrastructure.Handlers.ExternalApiHandlers.Authentication.VerificationToken
{
    public class VerificationTokenRequestHandler(
        IEitHttpClientFactory httpClientFactory,
        IConfiguration configuration,
        IServiceProvider serviceProvider)
        : BaseExternalApiRequestHandler<VerificationTokenRequest>(configuration, httpClientFactory, serviceProvider)
    {
        private static readonly CompositeFormat VerificationTokenRouteCompositeFormat = CompositeFormat.Parse(ApiManagerRoutes.VerificationTokenRoute);
        protected override async Task ProcessRequest(VerificationTokenRequest request, CancellationToken cancellationToken)
        {
            var baseUrl = (ApiManagerUrl);
            var url = string.Format(CultureInfo.InvariantCulture, VerificationTokenRouteCompositeFormat, baseUrl);
            await SendHttpRequestAsync<VerificationTokenRequest, Task>(
                HttpMethod.Post, url, request, cancellationToken).ConfigureAwait(false);
        }
    }
}
