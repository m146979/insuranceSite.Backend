using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Base;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.Authentication.CustomerPoliciesInquiry;
using InsuranceSite.BackEnd.Infrastructure.Annotations;

namespace InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Authentication.CustomerPoliciesInquiry
{
    public class CustomerPoliciesInquiryRequest : BaseExternalApiRequest<CustomerPoliciesInquiryResponse>
    {
        [UrlParam]
        public int? CustomerId { get; set; }

        [QueryStringParam]
        public string? NationalCode { get; set; }

        [QueryStringParam]
        public string? CompanyCode { get; set; }
    }
}
