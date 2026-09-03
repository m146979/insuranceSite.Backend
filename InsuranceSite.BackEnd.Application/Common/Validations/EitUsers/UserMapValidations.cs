using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.EitUsers.UserMap;
using FluentValidation;


namespace InsuranceSite.BackEnd.Application.Common.Validations.EitUsers
{
    public class UserMapUpdateRequestValidator : AbstractValidator<UserMapUpdateRequest>
    {
        public UserMapUpdateRequestValidator()
        {
            RuleFor(x => x.UserMapId)
                .GreaterThan(0)
                .WithMessage("مقدار آیدی نگاشت کاربر اشتباه است");

            RuleFor(x => x)
                .Must(x => !string.IsNullOrWhiteSpace(x.ProviderPassword) || x.IsActive.HasValue)
                .WithMessage("باید یکی یا هر دو مفدار پسورد کاربر یا وضعیت ارسال گردد.");
        }
    }

}