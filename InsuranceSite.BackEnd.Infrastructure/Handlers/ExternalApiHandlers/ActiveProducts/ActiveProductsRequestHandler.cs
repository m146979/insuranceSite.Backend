using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.ActiveProducts;
using System.Text;
using System.Globalization;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.ActiveProducts;


using InsuranceSite.BackEnd.Infrastructure.Handlers.ExternalApiHandlers.Base;

using InsuranceSite.BackEnd.Common.Routes;
using Microsoft.Extensions.Configuration;

namespace InsuranceSite.BackEnd.Infrastructure.Handlers.ExternalApiHandlers.ActiveProducts
{
    public class ActiveProductsRequestHandler(IEitHttpClientFactory httpClientFactory, IConfiguration configuration, IServiceProvider serviceProvider)
        : BaseExternalApiRequestHandler<ActiveProductsRequest, List<ActiveProductsResponse>>(configuration, httpClientFactory, serviceProvider)
    {
        private static readonly CompositeFormat AppActiveProductsRouteCompositeFormat = CompositeFormat.Parse(ApiManagerRoutes.AppActiveProductsRoute);
        protected override Task<List<ActiveProductsResponse>> ProcessRequest(ActiveProductsRequest request, CancellationToken cancellationToken)
        {
            ArgumentNullException.ThrowIfNull(request);
            return ProcessRequestAsync(request, cancellationToken);
        }

        private async Task<List<ActiveProductsResponse>> ProcessRequestAsync(ActiveProductsRequest request, CancellationToken cancellationToken)
        {
            string url;
            if (request.AppId.HasValue)
                url = string.Format(CultureInfo.InvariantCulture, AppActiveProductsRouteCompositeFormat, ApiManagerUrl);
            else
                url = string.Format(CultureInfo.InvariantCulture, ApiManagerRoutes.ActiveProductsRoute, ApiManagerUrl);
            return await SendHttpRequestAsync<ActiveProductsRequest, List<ActiveProductsResponse>>(
                HttpMethod.Get, url, request, cancellationToken).ConfigureAwait(false)
                ?? [];
        }
    }
}
