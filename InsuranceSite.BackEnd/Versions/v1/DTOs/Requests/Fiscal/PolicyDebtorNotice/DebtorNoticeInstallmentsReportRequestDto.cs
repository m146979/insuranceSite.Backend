namespace InsuranceSite.BackEnd.Versions.v1.DTOs.Requests.Fiscal.PolicyDebtorNotice
{
    public class DebtorNoticeInstallmentsReportRequestDto
    {
        public int? PolicyId { get; set; }
        public int? CustomerId { get; set; }
        public int? DebtorNoticeId { get; set; }
    }
}

