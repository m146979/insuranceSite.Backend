namespace InsuranceSite.BackEnd.Versions.v1.DTOs.Responses.BaseInfo.App
{
    internal class ClientAppDetailResponseDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Caption { get; set; } = string.Empty;
        public int IsActive { get; set; }
        public bool IsClientappExclusive { get; set; }
    }
}

