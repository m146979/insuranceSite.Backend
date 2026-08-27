using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Base;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.ActiveProducts;
using InsuranceSite.BackEnd.Infrastructure.Annotations;

namespace InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.ActiveProducts
{
    public class ActiveProductsRequest : BaseExternalApiRequest<List<ActiveProductsResponse>>
    {
        [UrlParam]
        public int? AppId { get; set; }
    }
}
