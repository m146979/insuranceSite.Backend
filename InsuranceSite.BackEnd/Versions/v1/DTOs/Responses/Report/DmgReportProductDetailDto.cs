namespace InsuranceSite.BackEnd.Versions.v1.DTOs.Responses.Report
{
    internal class DmgReportProductDetailDto
    {
        public int ProductId { get; set; }
        public int ReportId { get; set; }
        public string ReportName { get; set; } = null!;
    }
}

