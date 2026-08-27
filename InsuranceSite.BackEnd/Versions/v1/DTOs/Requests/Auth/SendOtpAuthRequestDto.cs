namespace InsuranceSite.BackEnd.Versions.v1.DTOs.Requests.Auth
{
    public class SendOtpAuthRequestDto
    {
        public VerifyCaptchaRequestDto VerifyCaptcha { get; set; } = new();
        public LoginFormDto FormData { get; set; } = new();
    }
}

