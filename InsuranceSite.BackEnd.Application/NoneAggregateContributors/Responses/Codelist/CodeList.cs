using InsuranceSite.BackEnd.Application.Common.Attributes;

namespace InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.Codelist
{
    [Cache]
    public class CodeList : BaseResponse
    {
        public int Id { get; set; }
        public string Caption { get; set; } = string.Empty;
        public byte IsActive { get; set; }
    }
}
