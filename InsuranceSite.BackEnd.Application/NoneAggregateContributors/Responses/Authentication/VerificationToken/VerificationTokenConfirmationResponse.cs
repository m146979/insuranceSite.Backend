using System.Text.Json.Serialization;

namespace InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.Authentication.VerificationToken
{
    public class VerificationTokenConfirmationResponse
    {
        [JsonPropertyName("isSuccess")]
        public bool IsSuccess { get; set; }

        [JsonPropertyName("message")]
        public string? Message { get; set; }
    }
}
