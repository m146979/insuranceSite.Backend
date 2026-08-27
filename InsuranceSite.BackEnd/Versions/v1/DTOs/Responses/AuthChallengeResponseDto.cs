namespace InsuranceSite.BackEnd.Versions.v1.DTOs.Responses
{
    internal class AuthChallengeResponseDto
    {
        public string Challenge { get; set; } = string.Empty;
        public int Difficulty { get; set; }
        public string Id { get; set; } = string.Empty;
        public string DataUrl { get; set; } = string.Empty;
    }
}

