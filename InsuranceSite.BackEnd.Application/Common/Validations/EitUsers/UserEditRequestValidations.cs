using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.EitUsers.UserMap;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.UserInfo;
using InsuranceSite.BackEnd.Common.Validators;
using InsuranceSite.BackEnd.Common.Messages;
using FluentValidation;

using System.Collections.Generic;
using System.Linq;



namespace InsuranceSite.BackEnd.Application.Common.Validations.EitUsers
{
    public class UserEditRequestValidations : AbstractValidator<UserEditRequest>
    {
        public UserEditRequestValidations()
        {
            RuleFor(request => request.CellphoneNumber)
             .Must(PhoneNumberValidator.IsValidIranianPhoneNumber)
             .WithMessage(CommonMessages.PhoneNumberIsNotValid)
             .When(x => !string.IsNullOrEmpty(x.CellphoneNumber));

            RuleFor(request => request.EmailAddress)
             .Must(EmailValidator.IsValidEmail)
             .WithMessage(CommonMessages.EmailAddressIsNotValid)
             .When(x => !string.IsNullOrEmpty(x.EmailAddress));

        }
    }
}
