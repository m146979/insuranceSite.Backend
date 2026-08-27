using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.InsuranceCorps;
using System.Text;
using System.Globalization;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.InsuranceCorps;

using InsuranceSite.BackEnd.Infrastructure.Handlers.ExternalApiHandlers.Base;

using InsuranceSite.BackEnd.Common.Routes;
using Microsoft.Extensions.Configuration;

namespace InsuranceSite.BackEnd.Infrastructure.Handlers.ExternalApiHandlers.InsuranceCorps
{
    public class GetInuranceCorpsRequestHandler(IEitHttpClientFactory httpClientFactory, IConfiguration configuration, IServiceProvider serviceProvider)
        : BaseExternalApiRequestHandler<GetInuranceCorpsRequest, List<GetInsuranceCorpsResponse>>(configuration, httpClientFactory, serviceProvider) {
            private static readonly CompositeFormat InsuranceCorpsRouteCompositeFormat = CompositeFormat.Parse(ApiManagerRoutes.InsuranceCorpsRoute);
        protected async override Task<List<GetInsuranceCorpsResponse>> ProcessRequest(GetInuranceCorpsRequest request, CancellationToken cancellationToken) {
            var baseUrl = (ApiManagerUrl);
            var url = string.Format(CultureInfo.InvariantCulture,InsuranceCorpsRouteCompositeFormat, baseUrl);
            return await SendHttpRequestAsync<GetInuranceCorpsRequest, List<GetInsuranceCorpsResponse>>(
                HttpMethod.Get, url, request, cancellationToken).ConfigureAwait(false)
                ?? new List<GetInsuranceCorpsResponse>();
        }
    }
}
