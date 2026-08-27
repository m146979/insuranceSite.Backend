namespace InsuranceSite.BackEnd.Versions.v1.DTOs.Responses.EitUsers
{
    internal class SessionResponseDto
    {
        public int ClientAppInfo { get; set; }
        public int Id { get; set; }
        public string IP { get; set; } = null!;
        public DateTime LoginTime { get; set; }
        public DateTime? LogoutTime { get; set; }
        public int Status { get; set; }
        public string UserAgent { get; set; } = null!;
        public string UserName { get; set; } = null!;
    }
}

