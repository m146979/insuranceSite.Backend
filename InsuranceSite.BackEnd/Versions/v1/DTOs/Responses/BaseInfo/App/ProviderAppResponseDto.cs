namespace InsuranceSite.BackEnd.Versions.v1.DTOs.Responses.BaseInfo.App
{
    internal class ProviderAppResponseDto
    {
        public int Id { get; set; }
        public string ProviderCorp { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Caption { get; set; } = string.Empty;
        public byte IsActive { get; set; }
        public short? ClientAppTypeID { get; set; }
        public short? IsCIICodingEnabled { get; set; }
        public short? DeveloperCorp { get; set; }
        public bool IsPrivate { get; set; }
        public bool IsClientappExclusive { get; set; }
    }
}

