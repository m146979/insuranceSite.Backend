using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Health.PreAuth;
using System.Text;
using System.Globalization;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.Health.HealthCareFcility;

using InsuranceSite.BackEnd.Infrastructure.Handlers.ExternalApiHandlers.Base;

using InsuranceSite.BackEnd.Common.Routes;
using Microsoft.Extensions.Configuration;

namespace InsuranceSite.BackEnd.Infrastructure.Handlers.ExternalApiHandlers.Health.HealthCareFacility
{
    internal class HealthCareFacilityUsersRequestHandler(
        IConfiguration configuration,
        IEitHttpClientFactory httpClientFactory,
        IServiceProvider serviceProvider)
        : BaseExternalApiRequestHandler<HealthCareFacilityUsersRequest, List<HealthCareFacilityUserResponse>>(configuration, httpClientFactory, serviceProvider) {
            private static readonly CompositeFormat MedicalCenterUsersRouteCompositeFormat = CompositeFormat.Parse(ApiManagerRoutes.MedicalCenterUsersRoute);
        protected override async Task<List<HealthCareFacilityUserResponse>> ProcessRequest(HealthCareFacilityUsersRequest request, CancellationToken cancellationToken) {
            var baseUrl = (ApiManagerUrl);
            var url = string.Format(CultureInfo.InvariantCulture,MedicalCenterUsersRouteCompositeFormat, baseUrl);

            return await SendHttpRequestAsync<HealthCareFacilityUsersRequest, List<HealthCareFacilityUserResponse>>(
                HttpMethod.Get, url, request, cancellationToken).ConfigureAwait(false)
                ?? new List<HealthCareFacilityUserResponse>();
        }
    }
}
