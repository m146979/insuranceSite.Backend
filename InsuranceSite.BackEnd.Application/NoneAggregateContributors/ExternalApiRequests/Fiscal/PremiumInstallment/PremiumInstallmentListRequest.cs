using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Base;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.Fiscal.PremiumInstallment;

namespace InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Fiscal.PremiumInstallment
{
    public class PremiumInstallmentListRequest : BaseODataRequest<List<PremiumInstallmentResponse>>
    {
        /// <summary>کد رایانه بیمه نامه — جهت فیلتر کردن سررسیدهای حق بیمه آن بیمه نامه</summary>
        public int? PolicyId { get; set; }
    }
}
