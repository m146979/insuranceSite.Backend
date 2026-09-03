using InsuranceSite.BackEnd.Versions.v1.DTOs.Responses.BaseResponses;

namespace InsuranceSite.BackEnd.Versions.v1.DTOs.Responses.Token
{
    internal class TokenResponseDto : BaseResponseDto
    {
        public string Token { get; set; } = null!;
        public UserDto User { get; set; } = null!;
    }
}

