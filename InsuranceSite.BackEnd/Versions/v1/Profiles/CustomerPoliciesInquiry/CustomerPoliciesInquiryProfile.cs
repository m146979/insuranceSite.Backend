using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Authentication.CustomerPoliciesInquiry;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.Authentication.CustomerPoliciesInquiry;
using InsuranceSite.BackEnd.Versions.v1.DTOs.Requests.CustomerPoliciesInquiry;
using InsuranceSite.BackEnd.Versions.v1.DTOs.Responses.CustomerPoliciesInquiry;
using Mapster;

namespace InsuranceSite.BackEnd.Versions.v1.Profiles.CustomerPoliciesInquiry
{
    internal sealed class CustomerPoliciesInquiryProfile : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            ArgumentNullException.ThrowIfNull(config);
            config.NewConfig<CustomerPoliciesInquiryRequestDto, CustomerPoliciesInquiryRequest>();

            config.NewConfig<CustomerPoliciesInquiryResponse, CustomerPoliciesInquiryResponseDto>();
        }
    }
}

