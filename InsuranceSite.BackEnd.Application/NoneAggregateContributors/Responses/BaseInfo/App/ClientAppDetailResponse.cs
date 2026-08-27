namespace InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.BaseInfo.App
{
    public class ClientAppDetailResponse
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Caption { get; set; } = string.Empty;
        public int IsActive { get; set; }
        public bool IsClientappExclusive { get; set; }
    }
}
