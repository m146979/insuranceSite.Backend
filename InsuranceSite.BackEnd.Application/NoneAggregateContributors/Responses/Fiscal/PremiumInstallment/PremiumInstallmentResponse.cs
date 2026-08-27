using System.Text.Json.Serialization;

namespace InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.Fiscal.PremiumInstallment
{
    public class PremiumInstallmentResponse
    {
        [JsonPropertyName("id")]
        public int? Id { get; set; }

        [JsonPropertyName("loanNoticeId")]
        public int? LoanNoticeId { get; set; }

        [JsonPropertyName("amount")]
        public decimal? Amount { get; set; }

        [JsonPropertyName("installmentDate")]
        public string? InstallmentDate { get; set; }

        [JsonPropertyName("installmentNo")]
        public byte? InstallmentNo { get; set; }

        [JsonPropertyName("usableAmount")]
        public decimal? UsableAmount { get; set; }

        [JsonPropertyName("bankIdentity")]
        public string? BankIdentity { get; set; }

        [JsonPropertyName("paymentIdentityNo")]
        public string? PaymentIdentityNo { get; set; }

        [JsonPropertyName("isLegalized")]
        public short? IsLegalized { get; set; }

        [JsonPropertyName("policyId")]
        public int? PolicyId { get; set; }

        [JsonPropertyName("insuranceLineId")]
        public short? InsuranceLineId { get; set; }

        [JsonPropertyName("payerCustomerId")]
        public int? PayerCustomerId { get; set; }

        [JsonPropertyName("installmentYear")]
        public byte? InstallmentYear { get; set; }

        [JsonPropertyName("loanNoticeKindId")]
        public short? LoanNoticeKindId { get; set; }

        [JsonPropertyName("customerId")]
        public int? CustomerId { get; set; }

        [JsonPropertyName("isActive")]
        public short? IsActive { get; set; }
    }
}
