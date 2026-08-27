namespace InsuranceSite.BackEnd.Versions.v1.DTOs.Requests.Auth
{
    public class VerifyCaptchaRequestDto
    {
        public string Challenge { get; set; } = string.Empty;
        public string Id { get; set; } = string.Empty;
        public int? Nonce { get; set; }
        public string Honeypot { get; set; } = string.Empty;
        public int? TimeTakenSeconds { get; set; }
    }
}

