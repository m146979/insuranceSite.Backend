using InsuranceSite.BackEnd.Versions.v1.DTOs.Requests.Base;

namespace InsuranceSite.BackEnd.Versions.v1.DTOs.Requests.Report
{
    internal class RequestReportCallRateSubmissionDto : BaseRequestDto
    {
        public int ProductId { get; set; }
        public int ReportYear { get; set; }
        public int ReportMonth { get; set; }
    }
}

