using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.EitUsers;
using FluentValidation;

namespace InsuranceSite.BackEnd.Application.Features.Sessions.Commands.TerminateSession
{
    public class TerminateSessionRequestValidator : AbstractValidator<TerminateSessionRequest>
    {
        public TerminateSessionRequestValidator()
        {
            RuleFor(x => x.SessionId)
                .NotEmpty()
                .WithMessage("شناسه نشست الزامی است")
                .GreaterThan(0)
                .WithMessage("شناسه نشست باید بزرگتر از صفر باشد");
        }
    }
}
