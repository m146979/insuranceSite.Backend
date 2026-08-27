using InsuranceSite.BackEnd.Versions.v1.DTOs.Responses.BaseResponses;
using System.Collections.ObjectModel;

namespace InsuranceSite.BackEnd.Versions.v1.DTOs.Responses.Report
{
    internal class ReportResponseDto : BaseResponseDto
    {
        public Collection<ProductStatsDto> ProductStats { get; } = new();
    }
}

