using InsuranceSite.BackEnd.Versions.v1.DTOs.Responses.BaseResponses;

namespace InsuranceSite.BackEnd.Versions.v1.DTOs.Responses.Health.PreAuth
{
    internal class PreAuthCountResponseDto : BaseResponseDto
    {
        public DateTime IntervalStartTime { get; set; }
        public DateTime IntervalEndTime { get; set; }
        public int Count { get; set; }
    }
}

