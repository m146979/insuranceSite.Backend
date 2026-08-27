using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Base;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.Health.PreAuth;
using InsuranceSite.BackEnd.Infrastructure.Annotations;
using System.ComponentModel.DataAnnotations;

namespace InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Health.PreAuth
{
    public class PreAuthCountRequest : BaseExternalApiRequest<List<PreAuthCountResponse>>
    {
        public PreAuthCountRequest(PreAuthCountRequest request)
        {
            if (request == null) throw new ArgumentNullException(nameof(request));

            FromCreateTime = request.FromCreateTime;
            ToCreateTime = request.ToCreateTime;
            IllnessTypeId = request.IllnessTypeId;
            Status = request.Status;
            ClientAppInfoId = request.ClientAppInfoId;
            Interval = request.Interval;
            IntervalType = request.IntervalType;
            CorpId = request.CorpId;
        }

        public PreAuthCountRequest() { }

        [QueryStringParam]
        public DateTime? FromCreateTime { get; set; }

        [QueryStringParam]
        public DateTime? ToCreateTime { get; set; }

        [QueryStringParam]
        public short? IllnessTypeId { get; set; }

        [QueryStringParam]
        public short? Status { get; set; }

        [QueryStringParam]
        public int? ClientAppInfoId { get; set; }

        [QueryStringParam]
        [Range(1, int.MaxValue, ErrorMessage = "بازه زمانی باید حداقل 1 باشد.")]
        public int? Interval { get; set; }

        [QueryStringParam]
        [Range(0, 2, ErrorMessage = "نوع بازه زمانی باید بین 0 و 2 باشد.")]
        public byte? IntervalType { get; set; }
    }

}
