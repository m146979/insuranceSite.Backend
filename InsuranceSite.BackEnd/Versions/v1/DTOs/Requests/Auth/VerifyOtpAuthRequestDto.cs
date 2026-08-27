namespace InsuranceSite.BackEnd.Versions.v1.DTOs.Requests.Auth
{
    public class VerifyOtpAuthRequestDto : LoginFormDto
    {
        public string Otp { get; set; } = string.Empty;
    }
}

