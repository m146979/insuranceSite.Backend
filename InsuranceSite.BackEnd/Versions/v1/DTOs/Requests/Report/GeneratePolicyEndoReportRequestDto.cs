using Microsoft.AspNetCore.Mvc;

namespace InsuranceSite.BackEnd.Versions.v1.DTOs.Requests.Report
{
    internal class GeneratePolicyEndoReportRequestDto
    {
        [FromQuery]
        public int? CorpId { get; set; }
        [FromQuery]
        public required string FromDate { get; set; }
        [FromQuery]
        public required string ToDate { get; set; }
        [FromQuery]
        public int? ClientAppInfoId { get; set; }
        [FromQuery]
        public bool? HasCollectionCondition { get; set; }
    }

}

