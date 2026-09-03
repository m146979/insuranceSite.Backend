using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.BaseInfo.EitUsers;
using FluentValidation;


namespace InsuranceSite.BackEnd.Application.Common.Validations.EitUsers
{
    public class ChangePasswordCommandValidator : AbstractValidator<ChangePasswordRequest>
    {
        public ChangePasswordCommandValidator()
        {
            RuleFor(x => x.OldPassword)
                .NotEmpty().WithMessage("کلمه عبور فعلی الزامی است.");

            RuleFor(x => x.NewPassword)
                .NotEmpty().WithMessage("کلمه عبور جدید الزامی است.")
                .MinimumLength(6).WithMessage("کلمه عبور باید حداقل ۶ کاراکتر باشد.")
                .NotEqual(x => x.OldPassword).WithMessage("کلمه عبور جدید نباید با کلمه عبور قبلی یکسان باشد.");
        }
    }

}