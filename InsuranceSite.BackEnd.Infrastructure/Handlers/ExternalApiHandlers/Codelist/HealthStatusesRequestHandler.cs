using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Codelist.Health;
using System.Text;
using System.Globalization;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.Codelist.Health;

using InsuranceSite.BackEnd.Infrastructure.Handlers.ExternalApiHandlers.Base;

using InsuranceSite.BackEnd.Common.Routes;
using Microsoft.Extensions.Configuration;

namespace InsuranceSite.BackEnd.Infrastructure.Handlers.ExternalApiHandlers.Codelist
{
    public class HealthStatusesRequestHandler(IConfiguration configuration, IEitHttpClientFactory httpClientFactory, IServiceProvider serviceProvider)
: BaseExternalApiRequestHandler<HealthStatusesRequest, List<HealthStatusesResponse>>(configuration, httpClientFactory, serviceProvider) {
    private static readonly CompositeFormat HealthStatusRouteCompositeFormat = CompositeFormat.Parse(ApiManagerRoutes.HealthStatusRoute);
        protected override async Task<List<HealthStatusesResponse>> ProcessRequest(HealthStatusesRequest request, CancellationToken cancellationToken) {
            var baseUrl = (ApiManagerUrl);
            var url = string.Format(CultureInfo.InvariantCulture,HealthStatusRouteCompositeFormat, baseUrl);
            return await SendHttpRequestAsync<HealthStatusesRequest, List<HealthStatusesResponse>>(
                HttpMethod.Get, url, request, cancellationToken).ConfigureAwait(false)
                ?? new List<HealthStatusesResponse>();
        }
    }
}
