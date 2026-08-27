using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Codelist.Product;
using System.Text;
using System.Globalization;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.Codelist;

using InsuranceSite.BackEnd.Infrastructure.Handlers.ExternalApiHandlers.Base;

using InsuranceSite.BackEnd.Common.Routes;
using Microsoft.Extensions.Configuration;

namespace InsuranceSite.BackEnd.Infrastructure.Handlers.ExternalApiHandlers.Codelist.Product
{
    public class ProductStatusCodelistRequestHandler(IConfiguration configuration, IEitHttpClientFactory httpClientFactory, IServiceProvider serviceProvider)
        : BaseExternalApiRequestHandler<ProductStatusCodelistRequest, List<ProductStatusResponse>>(configuration, httpClientFactory, serviceProvider) {
            private static readonly CompositeFormat ProductStatusRouteCompositeFormat = CompositeFormat.Parse(ApiManagerRoutes.ProductStatusRoute);

        protected override async Task<List<ProductStatusResponse>> ProcessRequest(ProductStatusCodelistRequest request, CancellationToken cancellationToken) {
            var baseUrl = (ApiManagerUrl);
            var url = string.Format(CultureInfo.InvariantCulture,ProductStatusRouteCompositeFormat, baseUrl);
            return await SendHttpRequestAsync<ProductStatusCodelistRequest, List<ProductStatusResponse>>(
                HttpMethod.Get, url, request, cancellationToken).ConfigureAwait(false)
                ?? new List<ProductStatusResponse>();

        }
    }
}
