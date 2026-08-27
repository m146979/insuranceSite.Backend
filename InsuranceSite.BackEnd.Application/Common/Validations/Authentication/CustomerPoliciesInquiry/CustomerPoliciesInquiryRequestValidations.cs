using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Authentication.CustomerPoliciesInquiry;
using FluentValidation;

namespace InsuranceSite.BackEnd.Application.Common.Validations.Authentication.CustomerPoliciesInquiry
{
    public class CustomerPoliciesInquiryRequestValidations : AbstractValidator<CustomerPoliciesInquiryRequest>
    {
        public CustomerPoliciesInquiryRequestValidations()
        {
            RuleFor(x => x.CustomerId)
                .NotNull()
                .WithMessage("شناسه بیمه گذار الزامی است");

            // طبق قوانین سرویس: فقط و فقط یکی از کد ملی یا شناسه ملی بیمه گذار باید دارای مقدار باشد
            RuleFor(x => x)
                .Must(x => !string.IsNullOrWhiteSpace(x.NationalCode) ^ !string.IsNullOrWhiteSpace(x.CompanyCode))
                .WithMessage("فقط یکی از کد ملی یا شناسه ملی بیمه گذار باید دارای مقدار باشد");
        }
    }
}
