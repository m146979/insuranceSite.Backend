using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.BaseInfo.App;
using System.Text;
using System.Globalization;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.Codelist.App;

using InsuranceSite.BackEnd.Infrastructure.Handlers.ExternalApiHandlers.Base;

using InsuranceSite.BackEnd.Common.Routes;
using Microsoft.Extensions.Configuration;

namespace InsuranceSite.BackEnd.Infrastructure.Handlers.ExternalApiHandlers.BaseInfo.App
{
    public class AllAppsBaseInfoRequestHandler(IEitHttpClientFactory httpClientFactory, IConfiguration configuration, IServiceProvider serviceProvider)
        : BaseExternalApiRequestHandler<AllAppsBaseInfoRequest, List<ProviderAppBaseInfoResponse>>(configuration, httpClientFactory, serviceProvider) {
            private static readonly CompositeFormat AppBaseInfoRouteCompositeFormat = CompositeFormat.Parse(ApiManagerRoutes.AppBaseInfoRoute);
        protected override async Task<List<ProviderAppBaseInfoResponse>> ProcessRequest(AllAppsBaseInfoRequest request, CancellationToken cancellationToken) {
            var baseUrl = (ApiManagerUrl);
            var url = string.Format(CultureInfo.InvariantCulture,AppBaseInfoRouteCompositeFormat, baseUrl);
            return await SendHttpRequestAsync<AllAppsBaseInfoRequest, List<ProviderAppBaseInfoResponse>>(
                HttpMethod.Get, url, request, cancellationToken).ConfigureAwait(false)
                ?? new List<ProviderAppBaseInfoResponse>();
        }
    }
}
