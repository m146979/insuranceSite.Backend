using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.Codelist;

namespace InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.InsuranceCorps
{
    public class GetInsuranceCorpsResponse : BaseResponse
    {
        public int Id { get; set; }
        public string Caption { get; set; } = string.Empty;
        public byte IsActive { get; set; }
    }
}
