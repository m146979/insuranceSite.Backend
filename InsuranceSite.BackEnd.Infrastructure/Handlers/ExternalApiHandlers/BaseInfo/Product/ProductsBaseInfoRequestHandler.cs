using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.BaseInfo.Product;
using System.Text;
using System.Globalization;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.BaseInfo.Prodcuts;

using InsuranceSite.BackEnd.Infrastructure.Handlers.ExternalApiHandlers.Base;

using InsuranceSite.BackEnd.Common.Routes;
using Microsoft.Extensions.Configuration;

namespace InsuranceSite.BackEnd.Infrastructure.Handlers.ExternalApiHandlers.BaseInfo.Product
{
    public class ProductsBaseInfoRequestHandler(IEitHttpClientFactory httpClientFactory, IConfiguration configuration, IServiceProvider serviceProvider)
        : BaseExternalApiRequestHandler<ProductsBaseInfoRequest, List<ProductsBaseInfoResponse>>(configuration, httpClientFactory, serviceProvider) {
            private static readonly CompositeFormat ProductsBaseInfoRouteCompositeFormat = CompositeFormat.Parse(ApiManagerRoutes.ProductsBaseInfoRoute);

        protected override async Task<List<ProductsBaseInfoResponse>> ProcessRequest(ProductsBaseInfoRequest request, CancellationToken cancellationToken) {
            var baseUrl = (ApiManagerUrl);
            var url = string.Format(CultureInfo.InvariantCulture,ProductsBaseInfoRouteCompositeFormat, baseUrl);
            return await SendHttpRequestAsync<ProductsBaseInfoRequest, List<ProductsBaseInfoResponse>>(
                HttpMethod.Get, url, request, cancellationToken).ConfigureAwait(false)
                ?? new List<ProductsBaseInfoResponse>();
        }
    }
}
