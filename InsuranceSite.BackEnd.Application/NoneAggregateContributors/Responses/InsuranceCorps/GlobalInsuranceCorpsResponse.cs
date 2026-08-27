using System.Collections.ObjectModel;
namespace InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.InsuranceCorps
{
    public class CorpApiVer
    {
        public int CorpId { get; set; }
        public string? FromDate { get; set; }
        public int Id { get; set; }
        public int IsActive { get; set; }
        public string ToDate { get; set; } = string.Empty;
        public string Ver { get; set; } = string.Empty;
    }

    public class GlobalInsuranceCorpsResponse : BaseResponse
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public int Type { get; set; }
        public int IsActive { get; set; }
        public bool IsAPIConsumer { get; set; }
        public bool IsAPIProvider { get; set; }
        public byte? hasMcpreauth { get; set; }
        public Collection<CorpApiVer> CorpApiVerList { get; } = new();
    }
}
