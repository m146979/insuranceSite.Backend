namespace InsuranceSite.BackEnd.Versions.v1.DTOs.Responses.Fiscal.PremiumInstallment
{
    internal class PremiumInstallmentResponseDto
    {
        public int? Id { get; set; }

        public int? LoanNoticeId { get; set; }

        public decimal? Amount { get; set; }

        public string? InstallmentDate { get; set; }

        public byte? InstallmentNo { get; set; }

        public decimal? UsableAmount { get; set; }

        public string? BankIdentity { get; set; }

        public string? PaymentIdentityNo { get; set; }

        public short? IsLegalized { get; set; }

        public int? PolicyId { get; set; }

        public short? InsuranceLineId { get; set; }

        public int? PayerCustomerId { get; set; }

        public byte? InstallmentYear { get; set; }

        public short? LoanNoticeKindId { get; set; }

        public int? CustomerId { get; set; }

        public short? IsActive { get; set; }
    }
}

