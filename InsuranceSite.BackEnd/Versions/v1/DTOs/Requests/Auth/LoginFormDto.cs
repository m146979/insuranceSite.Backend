namespace InsuranceSite.BackEnd.Versions.v1.DTOs.Requests.Auth
{
    public class LoginFormDto
    {
        public string? NationalCode { get; set; }
        public string? FidaCode { get; set; }
        public string? Mobile { get; set; }
        public string? BirthDate { get; set; }
        public string? NationalId { get; set; }
        public string? PersonComputerCode { get; set; }
        public string? PassportNumber { get; set; }
        public int? PersonStatus { get; set; }
        public string? CaptchaText { get; set; }
    }
}

