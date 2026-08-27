using InsuranceSite.BackEnd.Versions.v1.DTOs.Responses.BaseResponses;

namespace InsuranceSite.BackEnd.Versions.v1.DTOs.Responses.Login
{
    internal class AppLoginResponseDto : BaseResponseDto
    {
        public string AppToken { get; set; } = null!;

    }
}

