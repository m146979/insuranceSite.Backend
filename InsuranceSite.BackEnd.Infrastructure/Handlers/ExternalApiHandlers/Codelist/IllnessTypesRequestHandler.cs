using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Codelist.Health;
using System.Text;
using System.Globalization;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.Codelist.Health;

using InsuranceSite.BackEnd.Infrastructure.Handlers.ExternalApiHandlers.Base;

using InsuranceSite.BackEnd.Common.Routes;
using Microsoft.Extensions.Configuration;

namespace InsuranceSite.BackEnd.Infrastructure.Handlers.ExternalApiHandlers.Codelist
{
    public class IllnessTypesRequestHandler(IConfiguration configuration, IEitHttpClientFactory httpClientFactory, IServiceProvider serviceProvider)
    : BaseExternalApiRequestHandler<IllnessTypesRequest, List<IllnessTypesResponse>>(configuration, httpClientFactory, serviceProvider) {
        private static readonly CompositeFormat HealthIllnessTypesRouteCompositeFormat = CompositeFormat.Parse(ApiManagerRoutes.HealthIllnessTypesRoute);
        protected override async Task<List<IllnessTypesResponse>> ProcessRequest(IllnessTypesRequest request, CancellationToken cancellationToken) {
            var baseUrl = (ApiManagerUrl);
            var url = string.Format(CultureInfo.InvariantCulture,HealthIllnessTypesRouteCompositeFormat, baseUrl);
            return await SendHttpRequestAsync<IllnessTypesRequest, List<IllnessTypesResponse>>(
                HttpMethod.Get, url, request, cancellationToken).ConfigureAwait(false)
                ?? new List<IllnessTypesResponse>();

        }
    }
}
