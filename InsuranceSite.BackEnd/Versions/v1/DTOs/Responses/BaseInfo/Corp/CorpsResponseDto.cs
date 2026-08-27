namespace InsuranceSite.BackEnd.Versions.v1.DTOs.Responses.BaseInfo.Corp
{
    internal class CorpsResponseDto
    {
        public int Id { get; set; }
        public string Caption { get; set; } = string.Empty;
        public byte IsActive { get; set; }
    }
}

