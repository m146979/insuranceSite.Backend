
namespace InsuranceSite.BackEnd.Versions.v1.DTOs.Responses.Health
{
    internal sealed class HealthCareFacilityUserSimpleResponse
    {
        public int UserId { get; set; }
        public string UserName { get; set; } = null!;
        public string MobileNo { get; set; } = null!;
        public string CorpName { get; set; } = null!;
    }
}
