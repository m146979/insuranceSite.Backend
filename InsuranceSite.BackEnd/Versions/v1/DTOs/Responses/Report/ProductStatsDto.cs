namespace InsuranceSite.BackEnd.Versions.v1.DTOs.Responses.Report
{
    internal class ProductStatsDto
    {
        public int? Faild { get; set; }
        public int Feature { get; set; }
        public int? Running { get; set; }
        public int Succeed { get; set; }
        public string Title { get; set; } = null!;
        public int Total { get; set; }
        public string URL { get; set; } = null!;
    }
}

