using InsuranceSite.BackEnd.Versions.v1.DTOs.Responses.BaseResponses;

namespace InsuranceSite.BackEnd.Versions.v1.DTOs.Responses.Login
{
    public class LoginResponseDto : BaseResponseDto
    {
        public string AuthenticationToken { get; set; } = string.Empty;
        public byte? NeedPasswordChange { get; set; }
        public string FarsiName { get; set; } = string.Empty;
        public int UserId { get; set; }
        public string UserName { get; set; } = string.Empty;
    }
}

