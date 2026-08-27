using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Base;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.Authentication.CustomerPoliciesInquiry;
using InsuranceSite.BackEnd.Infrastructure.Annotations;

namespace InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Authentication.BimegozarCodes
{
    /// <summary>
    /// GET {ApiManager}/Api/BimeApi/final/common/customers/{customerId}/policies-inquiry
    /// Reuses the CustomerPoliciesInquiry response shape; CustomerId is required here.
    /// </summary>
    public class BimegozarPoliciesInquiryRequest : BaseExternalApiRequest<CustomerPoliciesInquiryResponse>
    {
        [UrlParam]
        public int CustomerId { get; set; }
    }
}
