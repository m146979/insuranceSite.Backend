using System.Text.Json.Serialization;

namespace InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.Health.HealthCareFcility
{
    public class HealthCareFacilityUserResponse
    {
        [JsonPropertyName("UserId")]
        public int UserId { get; set; }

        [JsonPropertyName("UserName")]
        public string? UserName { get; set; }

        [JsonPropertyName("FarsiName")]
        public string? FarsiName { get; set; }

        [JsonPropertyName("EmailAddress")]
        public string? EmailAddress { get; set; }

        [JsonPropertyName("CellphoneNumber")]
        public string? CellphoneNumber { get; set; }

        [JsonPropertyName("IsActive")]
        public int IsActive { get; set; }
    }
}
