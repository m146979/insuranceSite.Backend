namespace InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.Health.PreAuth
{
    public class PreAuthCountResponse : BaseResponse
    {
        public DateTime IntervalStartTime { get; set; }
        public DateTime IntervalEndTime { get; set; }
        public int Count { get; set; }
    }

}
