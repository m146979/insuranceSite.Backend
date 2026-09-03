using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Health.PreAuth;
using System.Text;
using System.Globalization;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.Health.PreAuth;

using InsuranceSite.BackEnd.Common.Constants;
using InsuranceSite.BackEnd.Infrastructure.Handlers.ExternalApiHandlers.Base;

using InsuranceSite.BackEnd.Common.Routes;
using Microsoft.Extensions.Configuration;

namespace InsuranceSite.BackEnd.Infrastructure.Handlers.ExternalApiHandlers.Health.PreAuth
{
    public class PreAuthCountRequestHandler(
        IConfiguration configuration,
        IEitHttpClientFactory httpClientFactory,
        IServiceProvider serviceProvider)
        : BaseExternalApiRequestHandler<PreAuthCountRequest, List<PreAuthCountResponse>>(configuration, httpClientFactory, serviceProvider)
    {
        private static readonly CompositeFormat HealthMCPreAuthCountRouteCompositeFormat = CompositeFormat.Parse(ApiManagerRoutes.HealthMCPreAuthCountRoute);
        protected override Task<List<PreAuthCountResponse>> ProcessRequest(PreAuthCountRequest request, CancellationToken cancellationToken)
        {
            ArgumentNullException.ThrowIfNull(request);
            return ProcessRequestAsync(request, cancellationToken);
        }

        private async Task<List<PreAuthCountResponse>> ProcessRequestAsync(PreAuthCountRequest request, CancellationToken cancellationToken)
        {
            request.ClientAppInfoId = AppConstants.MCPreAuthClientAppInfo;
            var baseUrl = (ApiManagerUrl);
            var url = string.Format(CultureInfo.InvariantCulture, HealthMCPreAuthCountRouteCompositeFormat, baseUrl);

            return await SendHttpRequestAsync<PreAuthCountRequest, List<PreAuthCountResponse>>(
                HttpMethod.Get, url, request, cancellationToken).ConfigureAwait(false)
                ?? [];
        }
    }
}
