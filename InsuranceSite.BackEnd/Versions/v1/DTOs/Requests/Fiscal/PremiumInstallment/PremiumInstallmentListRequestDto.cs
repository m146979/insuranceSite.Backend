namespace InsuranceSite.BackEnd.Versions.v1.DTOs.Requests.Fiscal.PremiumInstallment
{
    public class PremiumInstallmentListRequestDto
    {
        /// <summary>کد رایانه بیمه نامه — جهت فیلتر کردن سررسیدهای حق بیمه آن بیمه نامه</summary>
        public int? PolicyId { get; set; }
    }
}

