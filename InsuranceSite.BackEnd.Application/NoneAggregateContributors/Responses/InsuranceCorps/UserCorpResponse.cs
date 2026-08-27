using System.Collections.ObjectModel;
namespace InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.InsuranceCorps
{
    public class UserCorpResponse : BaseResponse
    {
        public Collection<object> CorpApiVerList { get; } = new();
        public int Id { get; set; }
        public byte IsActive { get; set; }
        public bool IsAPIConsumer { get; set; }
        public bool IsAPIProvider { get; set; }
        public string Logo { get; set; } = null!;
    }
}
