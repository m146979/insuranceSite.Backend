using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.BaseInfo.App;
using System.Text;
using System.Globalization;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.Codelist.App;

using InsuranceSite.BackEnd.Infrastructure.Handlers.ExternalApiHandlers.Base;

using InsuranceSite.BackEnd.Common.Routes;
using Microsoft.Extensions.Configuration;

namespace InsuranceSite.BackEnd.Infrastructure.Handlers.ExternalApiHandlers.BaseInfo.App
{
    public class AppBaseInfoRequestHandler(IEitHttpClientFactory httpClientFactory, IConfiguration configuration, IServiceProvider serviceProvider)
        : BaseExternalApiRequestHandler<AppBaseInfoRequest, List<AppBaseInfoResponse>>(configuration, httpClientFactory, serviceProvider) {
            private static readonly CompositeFormat AppBaseInfoRouteCompositeFormat = CompositeFormat.Parse(ApiManagerRoutes.AppBaseInfoRoute);
        protected override async Task<List<AppBaseInfoResponse>> ProcessRequest(AppBaseInfoRequest request, CancellationToken cancellationToken) {
            var baseUrl = (ApiManagerUrl);
            var url = string.Format(CultureInfo.InvariantCulture,AppBaseInfoRouteCompositeFormat, baseUrl);
            return await SendHttpRequestAsync<AppBaseInfoRequest, List<AppBaseInfoResponse>>(
                HttpMethod.Get, url, request, cancellationToken).ConfigureAwait(false)
                ?? new List<AppBaseInfoResponse>();
        }
    }
}
