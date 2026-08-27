using InsuranceSite.BackEnd.Versions.v1.DTOs.Responses.BaseResponses;

namespace InsuranceSite.BackEnd.Versions.v1.DTOs.Responses.Codelist
{
    internal class CodeListDto : BaseResponseDto
    {
        public int Id { get; set; }
        public string Caption { get; set; } = string.Empty;
        public byte IsActive { get; set; }
    }
}

