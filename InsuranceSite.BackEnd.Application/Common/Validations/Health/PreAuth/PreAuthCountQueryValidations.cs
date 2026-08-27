using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Health.PreAuth;
using FluentValidation;

namespace InsuranceSite.BackEnd.Application.NoneAggregateContributors.Queries.Health.PreAuth
{
    public class PreAuthCountQueryValidator : AbstractValidator<PreAuthCountRequest>
    {
        public PreAuthCountQueryValidator()
        {
            RuleFor(x => x.FromCreateTime)
                .LessThanOrEqualTo(x => x.ToCreateTime)
                .WithMessage("تاریخ شروع نمی\u200Cتواند بعد از تاریخ پایان باشد.");

            RuleFor(x => x.ToCreateTime)
                .Must((model, toDate) => IsWithinOneYear(model.FromCreateTime, toDate))
                .WithMessage("فاصله از تاریخ تا تاریخ نمی\u200Cتواند بیشتر از یک سال باشد.");

            RuleFor(x => x.Interval)
                .NotNull().WithMessage("بازه زمانی نمی\u200Cتواند خالی باشد.")
                .GreaterThan(0).WithMessage("بازه زمانی باید حداقل 1 باشد.")
                .Must((model, interval) => IsValidInterval(model.IntervalType, interval))
                .WithMessage("مقدار بازه زمانی نامعتبر است.");

            RuleFor(x => x.IntervalType)
                .NotNull().WithMessage("نوع بازه زمانی نمی\u200Cتواند خالی باشد.")
                .InclusiveBetween((byte)0, (byte)2).WithMessage("نوع بازه زمانی باید بین 0 و 2 باشد.");


        }

        private static bool IsWithinOneYear(DateTime? fromDate, DateTime? toDate)
        {
            if (fromDate.HasValue && toDate.HasValue)
            {
                return (toDate.Value - fromDate.Value).TotalDays <= 366;
            }
            return true;
        }

        private static bool IsValidInterval(byte? intervalType, int? interval)
        {
            if (!intervalType.HasValue || !interval.HasValue) return true;

            return intervalType switch
            {
                0 => interval >= 15 && interval <= 59, 
                1 => interval >= 1 && interval <= 24,  
                2 => interval >= 1 && interval <= 366,  
                _ => false
            };
        }
    }
}
