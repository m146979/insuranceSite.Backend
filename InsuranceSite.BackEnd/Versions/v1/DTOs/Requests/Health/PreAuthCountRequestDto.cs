using InsuranceSite.BackEnd.Versions.v1.DTOs.Requests.Base;
using System.Collections.ObjectModel;

namespace InsuranceSite.BackEnd.Versions.v1.DTOs.Requests.Health
{

    public class PreAuthCountRequestDto : BaseRequestDto
    {
        public DateTime? FromCreateTime { get; set; }

        public DateTime? ToCreateTime { get; set; }

        public short? IllnessTypeId { get; set; }

        public short? Status { get; set; }

        public int? Interval { get; set; }

        public byte? IntervalType { get; set; }

        public Collection<int> CorpList { get; } = new();
    }


}

