using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Authentication.Otp;
using InsuranceSite.BackEnd.Common.Validators;
using InsuranceSite.BackEnd.Common.Messages;
using FluentValidation;

using System.Collections.Generic;
using System.Linq;



namespace InsuranceSite.BackEnd.Application.Common.Validations.Authentication.Otp
{
    public class SendOtpToUserRequestValidations : AbstractValidator<SendOtpToUserRequest>
    {
        public SendOtpToUserRequestValidations()
        {
            RuleFor(x => x.CellPhoneNumber)
                .Must(PhoneNumberValidator.IsValidIranianPhoneNumber)
                .WithMessage(CommonMessages.PhoneNumberIsNotValid)
                .When(x => !string.IsNullOrEmpty(x.CellPhoneNumber));
        }
    }
}
