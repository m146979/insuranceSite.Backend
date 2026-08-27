using FluentValidation;
using InsuranceSite.BackEnd.Common.Utilities.Converters.DateTimeTools;


namespace Application.ExternalApiRequests.Report
{
    namespace InsuranceSite.BackEnd.Application.Validators.ReportValidators
    {
        public class PolicyEndoReportApiRequestValidator : AbstractValidator<PolicyEndoReportApiRequest>
        {
            public PolicyEndoReportApiRequestValidator()
            {
                RuleFor(x => x.ReportUrl)
                    .NotEmpty()
                    .WithMessage("آدرس گزارش الزامی است");

                RuleFor(x => x.FromPolicyIssuDate)
                    .NotEmpty()
                    .WithMessage("تاریخ شروع صدور بیمه\u200Cنامه الزامی است")
                    .Must((fromDate) =>
                    {
                        try
                        {
                            string convertedDate = DateTimeExtensions.ConvertPersianDigitsToEnglish(fromDate);
                            convertedDate.IsPersianDate();
                            return true;
                        }
                        catch
                        {
                            return false;
                        }
                    })
                    .WithMessage("تاریخ شروع صدور بیمه\u200Cنامه باید در فرمت تاریخ شمسی معتبر باشد (YYYY/MM/DD)");

                RuleFor(x => x.ToPolicyIssuDate)
                    .NotEmpty()
                    .WithMessage("تاریخ پایان صدور بیمه\u200Cنامه الزامی است")
                    .Must((toDate) =>
                    {
                        try
                        {
                            string convertedDate = DateTimeExtensions.ConvertPersianDigitsToEnglish(toDate);
                            convertedDate.IsPersianDate();
                            return true;
                        }
                        catch
                        {
                            return false;
                        }
                    })
                    .WithMessage("تاریخ پایان صدور بیمه\u200Cنامه باید در فرمت تاریخ شمسی معتبر باشد (YYYY/MM/DD)");

                RuleFor(x => x)
                    .Must(x => IsToDateAfterFromDate(x.FromPolicyIssuDate, x.ToPolicyIssuDate))
                    .WithMessage("تاریخ پایان صدور بیمه\u200Cنامه باید بعد از تاریخ شروع صدور بیمه\u200Cنامه باشد")
                    .When(x => !string.IsNullOrEmpty(x.FromPolicyIssuDate) && !string.IsNullOrEmpty(x.ToPolicyIssuDate));

                RuleFor(x => x.InsuranceLineIds)
                    .Must(BeValidIdList)
                    .When(x => !string.IsNullOrEmpty(x.InsuranceLineIds))
                    .WithMessage("فرمت شناسه\u200Cهای خطوط بیمه نامعتبر است. باید به صورت اعداد جدا شده با کاما باشد (مثال: 1,2,3)");

                RuleFor(x => x.ClientAppInfoId)
                    .GreaterThan(0)
                    .When(x => x.ClientAppInfoId.HasValue)
                    .WithMessage("شناسه برنامه باید بزرگتر از صفر باشد");

                RuleFor(x => x.HasCollectionCondition)
                    .Must(x => x == 0 || x == 1)
                    .When(x => x.HasCollectionCondition.HasValue)
                    .WithMessage("مقدار شرط وصول باید 0 یا 1 باشد");
            }

            private static bool IsToDateAfterFromDate(string fromDate, string toDate)
            {
                try
                {
                    string convertedFromDate = DateTimeExtensions.ConvertPersianDigitsToEnglish(fromDate);
                    string convertedToDate = DateTimeExtensions.ConvertPersianDigitsToEnglish(toDate);

                    string[] fromParts = convertedFromDate.Split('/');
                    string[] toParts = convertedToDate.Split('/');

                    if (fromParts.Length != 3 || toParts.Length != 3)
                        return false;

                    if (!int.TryParse(fromParts[0], out int fromYear) ||
                        !int.TryParse(fromParts[1], out int fromMonth) ||
                        !int.TryParse(fromParts[2], out int fromDay) ||
                        !int.TryParse(toParts[0], out int toYear) ||
                        !int.TryParse(toParts[1], out int toMonth) ||
                        !int.TryParse(toParts[2], out int toDay))
                        return false;

                    if (toYear > fromYear)
                        return true;
                    if (toYear < fromYear)
                        return false;

                    if (toMonth > fromMonth)
                        return true;
                    if (toMonth < fromMonth)
                        return false;

                    return toDay >= fromDay;
                }
                catch
                {
                    return false;
                }
            }

            private static bool BeValidIdList(string idList)
            {
                if (string.IsNullOrWhiteSpace(idList))
                    return true;

                string convertedIdList = DateTimeExtensions.ConvertPersianDigitsToEnglish(idList);

                var ids = convertedIdList.Split(',');
                foreach (var id in ids)
                {
                    if (!int.TryParse(id.Trim(), out int _))
                        return false;
                }
                return true;
            }


        }
    }
}