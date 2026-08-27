using InsuranceSite.BackEnd.Versions.v1.DTOs.Requests.Base;

namespace InsuranceSite.BackEnd.Versions.v1.DTOs.Requests.Report
{
    internal class ReportRequestDto : BaseRequestDto
    {
        public string ApiURL { get; set; } = null!;
        public int? Product { get; set; }
        public int Provider { get; set; }
        public int Consumer { get; set; }
        public string FromDate { get; set; } = null!;
        public string ToDate { get; set; } = null!;
    }
}

