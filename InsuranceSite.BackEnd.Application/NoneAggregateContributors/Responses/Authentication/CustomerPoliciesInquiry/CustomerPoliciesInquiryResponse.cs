using System.Text.Json.Serialization;
using System.Collections.ObjectModel;

namespace InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.Authentication.CustomerPoliciesInquiry
{
    public class CustomerPoliciesInquiryResponse
    {
        [JsonPropertyName("customerId")]
        public int? CustomerId { get; set; }

        [JsonPropertyName("customerFullName")]
        public string? CustomerFullName { get; set; }

        [JsonPropertyName("policyId")]
        public int? PolicyId { get; set; }

        [JsonPropertyName("insuranceLineId")]
        public short? InsuranceLineId { get; set; }

        [JsonPropertyName("ciNumber")]
        public string? CINumber { get; set; }

        [JsonPropertyName("policiesInfo")]
        public Collection<CustomerPoliciesInquiryPoliciesInfoResponse> PoliciesInfo { get; } = new();
    }
}
