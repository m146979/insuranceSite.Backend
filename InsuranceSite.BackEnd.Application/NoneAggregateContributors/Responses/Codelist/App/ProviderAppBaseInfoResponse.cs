namespace InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.Codelist.App
{
    public class ProviderAppBaseInfoResponse : CodeList
    {
        public string? ProviderCorp { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public short? ClientAppTypeID { get; set; }
        public short? IsCIICodingEnabled { get; set; }
        public short? DeveloperCorp { get; set; }
        public bool IsPrivate { get; set; }
        public bool IsClientappExclusive { get; set; }
    }
}
