using System.Text.Json.Serialization;

namespace InsuranceSite.BackEnd.Versions.v1.DTOs.Responses.VerificationToken
{
    public class VerificationTokenConfirmationResponseDto
    {
        [JsonPropertyName("isSuccess")]
        public bool IsSuccess { get; set; }

        [JsonPropertyName("message")]
        public string? Message { get; set; }
    }
}

