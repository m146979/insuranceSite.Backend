namespace InsuranceSite.BackEnd.Versions.v1.DTOs.Requests.Captcha
{
    public class VerifyCaptchaRequestDto
    {
        public string Id { get; set; } = string.Empty;
        public string Challenge { get; set; } = string.Empty;
        public string CaptchaText { get; set; } = string.Empty;
        public int? Nonce { get; set; }
        public int? Difficulty { get; set; }
    }
}

