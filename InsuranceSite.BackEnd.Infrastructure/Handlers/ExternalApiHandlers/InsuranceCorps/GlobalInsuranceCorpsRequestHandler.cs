using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.InsuranceCorps;
using System.Text;
using System.Globalization;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.InsuranceCorps;

using InsuranceSite.BackEnd.Infrastructure.Handlers.ExternalApiHandlers.Base;

using InsuranceSite.BackEnd.Common.Routes;
using Microsoft.Extensions.Configuration;

namespace InsuranceSite.BackEnd.Infrastructure.Handlers.ExternalApiHandlers.InsuranceCorps
{
    public class GlobalInsuranceCorpsRequestHandler(IEitHttpClientFactory httpClientFactory, IConfiguration configuration, IServiceProvider serviceProvider)
        : BaseExternalApiRequestHandler<GlobalInsuranceCorpsRequest, List<GlobalInsuranceCorpsResponse>>(configuration, httpClientFactory, serviceProvider) {
            private static readonly CompositeFormat GlobalInsuranceCorpsRouteCompositeFormat = CompositeFormat.Parse(ApiManagerRoutes.GlobalInsuranceCorpsRoute);
        protected override async Task<List<GlobalInsuranceCorpsResponse>> ProcessRequest(GlobalInsuranceCorpsRequest request, CancellationToken cancellationToken) {
            var baseUrl = (ApiManagerUrl);
            var url = string.Format(CultureInfo.InvariantCulture,GlobalInsuranceCorpsRouteCompositeFormat, baseUrl);
            return await SendHttpRequestAsync<GlobalInsuranceCorpsRequest, List<GlobalInsuranceCorpsResponse>>(
                HttpMethod.Get, url, request, cancellationToken).ConfigureAwait(false)
                ?? new List<GlobalInsuranceCorpsResponse>();
        }
    }
}
