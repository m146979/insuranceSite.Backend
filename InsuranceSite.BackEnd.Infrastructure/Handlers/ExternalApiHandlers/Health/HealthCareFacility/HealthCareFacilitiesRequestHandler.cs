using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Health.PreAuth;
using System.Text;
using System.Globalization;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.Health.HealthCareFcility;

using InsuranceSite.BackEnd.Infrastructure.Handlers.ExternalApiHandlers.Base;

using InsuranceSite.BackEnd.Common.Routes;
using Microsoft.Extensions.Configuration;

namespace InsuranceSite.BackEnd.Infrastructure.Handlers.ExternalApiHandlers.Health.HealthCareFacility
{
    public class HealthCareFacilitiesRequestHandler(
        IConfiguration configuration,
        IEitHttpClientFactory httpClientFactory,
        IServiceProvider serviceProvider)
        : BaseExternalApiRequestHandler<HealthCareFacilitiesRequest, List<HealthCareFacilityResponse>>(configuration, httpClientFactory, serviceProvider) {
            private static readonly CompositeFormat MedicalCentersRouteCompositeFormat = CompositeFormat.Parse(ApiManagerRoutes.MedicalCentersRoute);
        protected override async Task<List<HealthCareFacilityResponse>> ProcessRequest(HealthCareFacilitiesRequest request, CancellationToken cancellationToken) {
            var baseUrl = (ApiManagerUrl);
            var url = string.Format(CultureInfo.InvariantCulture,MedicalCentersRouteCompositeFormat, baseUrl);

            return await SendHttpRequestAsync<HealthCareFacilitiesRequest, List<HealthCareFacilityResponse>>(
                HttpMethod.Get, url, request, cancellationToken).ConfigureAwait(false)
                ?? new List<HealthCareFacilityResponse>();
        }
    }
}
