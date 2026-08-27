using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.BaseInfo.App;
using System.Text;
using System.Globalization;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.Codelist.App;

using InsuranceSite.BackEnd.Infrastructure.Handlers.ExternalApiHandlers.Base;

using InsuranceSite.BackEnd.Common.Routes;
using Microsoft.Extensions.Configuration;

namespace InsuranceSite.BackEnd.Infrastructure.Handlers.ExternalApiHandlers.BaseInfo.App
{
    public class ProviderAppBaseInfoRequestHandler(IEitHttpClientFactory httpClientFactory, IConfiguration configuration, IServiceProvider serviceProvider)
        : BaseExternalApiRequestHandler<ProviderAppBaseInfoRequest, List<ProviderAppBaseInfoResponse>>(configuration, httpClientFactory, serviceProvider) {
            private static readonly CompositeFormat GetProviderAppsRouteCompositeFormat = CompositeFormat.Parse(ApiManagerRoutes.GetProviderAppsRoute);
        protected override async Task<List<ProviderAppBaseInfoResponse>> ProcessRequest(ProviderAppBaseInfoRequest request, CancellationToken cancellationToken) {
                var baseUrl = (ApiManagerUrl);
                var url = string.Format(CultureInfo.InvariantCulture,GetProviderAppsRouteCompositeFormat, baseUrl);
                return await SendHttpRequestAsync<ProviderAppBaseInfoRequest, List<ProviderAppBaseInfoResponse>>(
                    HttpMethod.Post, url, request, cancellationToken).ConfigureAwait(false)
                    ?? new List<ProviderAppBaseInfoResponse>();
            }

    }
}
