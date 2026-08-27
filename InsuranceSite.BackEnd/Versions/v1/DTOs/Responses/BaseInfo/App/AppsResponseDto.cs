using InsuranceSite.BackEnd.Versions.v1.DTOs.Responses.Codelist;

namespace InsuranceSite.BackEnd.Versions.v1.DTOs.Responses.BaseInfo.App
{
    internal class AppsResponseDto
    {
        public int Id { get; set; }
        public string Caption { get; set; } = string.Empty;
        public byte IsActive { get; set; }
    }
}

