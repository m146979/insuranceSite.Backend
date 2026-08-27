using System.Text.Json.Serialization;

namespace InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.Authentication.CustomerPoliciesInquiry
{
    public class CustomerPoliciesInquiryPoliciesInfoResponse
    {
        [JsonPropertyName("fiscalPolicyId")]
        public int? FiscalPolicyId { get; set; }

        [JsonPropertyName("policyId")]
        public int? PolicyId { get; set; }

        [JsonPropertyName("insuranceLineId")]
        public short? InsuranceLineId { get; set; }

        [JsonPropertyName("issuDate")]
        public string? IssuDate { get; set; }

        [JsonPropertyName("policyNo")]
        public int? PolicyNo { get; set; }

        [JsonPropertyName("payerCustomerId")]
        public int? PayerCustomerId { get; set; }

        [JsonPropertyName("customerId")]
        public int? CustomerId { get; set; }

        [JsonPropertyName("insuranceLineCaption")]
        public string? InsuranceLineCaption { get; set; }

        [JsonPropertyName("policyFullNo")]
        public string? PolicyFullNo { get; set; }

        [JsonPropertyName("beginDate")]
        public string? BeginDate { get; set; }

        [JsonPropertyName("endDate")]
        public string? EndDate { get; set; }

        [JsonPropertyName("ciNumber")]
        public string? CINumber { get; set; }

        [JsonPropertyName("extraDepositIdentityNo")]
        public string? ExtraDepositIdentityNo { get; set; }

        [JsonPropertyName("universalYearlyReportEnabled")]
        public bool? UniversalYearlyReportEnabled { get; set; }

        [JsonPropertyName("extraDepositEnabled")]
        public bool? ExtraDepositEnabled { get; set; }

        [JsonPropertyName("loanListEnabled")]
        public bool? LoanListEnabled { get; set; }

        [JsonPropertyName("policyDetailEnabled")]
        public bool? PolicyDetailEnabled { get; set; }

        [JsonPropertyName("loanInquiryEnabled")]
        public bool? LoanInquiryEnabled { get; set; }

        [JsonPropertyName("insuredPepoleEnabled")]
        public bool? InsuredPepoleEnabled { get; set; }

        [JsonPropertyName("reservedProfitInquiryEnabled")]
        public bool? ReservedProfitInquiryEnabled { get; set; }

        [JsonPropertyName("policyFinalStatusReportEnabled")]
        public bool? PolicyFinalStatusReportEnabled { get; set; }

        [JsonPropertyName("insurerCommitmentsReportEnabled")]
        public bool? InsurerCommitmentsReportEnabled { get; set; }

        [JsonPropertyName("policyGeneralConditionEnabled")]
        public bool? PolicyGeneralConditionEnabled { get; set; }

        [JsonPropertyName("premiumInstallmentsPrintEnabled")]
        public bool? PremiumInstallmentsPrintEnabled { get; set; }

        [JsonPropertyName("premiumInstallmentsReportPrintEnabled")]
        public bool? PremiumInstallmentsReportPrintEnabled { get; set; }

        [JsonPropertyName("loanInstallmentsReportEnabled")]
        public bool? LoanInstallmentsReportEnabled { get; set; }

        [JsonPropertyName("loanContractPrintEnabled")]
        public bool? LoanContractPrintEnabled { get; set; }
    }
}
