using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.DynamicReport;
using FluentValidation;

namespace InsuranceSite.BackEnd.Application.Validators.ReportValidators
{
    public class GetRawDynamicReportRequestValidator : AbstractValidator<GetRawDynamicReportRequest>
    {
        private static readonly string[] AllowedMethods = ["GET", "POST", "PUT", "PATCH", "DELETE"];

        public GetRawDynamicReportRequestValidator()
        {
            RuleFor(x => x.ApiUrl)
                .NotEmpty()
                .Must(IsRelativeApiManagerPath)
                .WithMessage("آدرس گزارش باید یک مسیر نسبی معتبر در ApiManager باشد");

            RuleFor(x => x.HttpMethod)
                .Must(method => AllowedMethods.Contains(method, StringComparer.OrdinalIgnoreCase))
                .WithMessage("متد HTTP گزارش پشتیبانی نمی\u200Cشود");
        }

        private static bool IsRelativeApiManagerPath(string apiUrl) =>
            Uri.TryCreate(apiUrl, UriKind.Relative, out _) &&
            !apiUrl.StartsWith("/", StringComparison.Ordinal) &&
            !apiUrl.Contains("..", StringComparison.Ordinal);
    }
}
