using InsuranceSite.BackEnd.Versions.v1.DTOs.Requests.Base;

namespace InsuranceSite.BackEnd.Versions.v1.DTOs.Requests.Token
{
    internal class TokenValidationRequestDto : BaseRequestDto
    {
        public string Token { get; set; } = null!;
    }
}

