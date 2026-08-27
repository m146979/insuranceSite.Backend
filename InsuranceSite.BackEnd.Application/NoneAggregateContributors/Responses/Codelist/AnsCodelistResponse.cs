using InsuranceSite.BackEnd.Application.Common.Attributes;

namespace InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.Codelist
{
    [Cache]
    public class AnsCodelistResponse : BaseResponse
    {
        public int Code { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string TypeName { get; set; } = string.Empty;
    }
}
