using System.Text.Json.Serialization;
using System.Collections.ObjectModel;

namespace InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.Health.HealthCareFcility
{
    public class HealthCareFacilityResponse : BaseResponse
    {
        [JsonPropertyName("AppServerAddresses")]
        public Collection<string> AppServerAddresses { get; } = new();

        [JsonPropertyName("CIICorpId")]
        public string? CIICorpId { get; set; }

        [JsonPropertyName("DBChangeScriptIsEnabled")]
        public int DBChangeScriptIsEnabled { get; set; }

        [JsonPropertyName("HealthCareFacilityId")]
        public string? HealthCareFacilityId { get; set; }

        [JsonPropertyName("Id")]
        public int Id { get; set; }

        [JsonPropertyName("IsActive")]
        public int IsActive { get; set; }

        [JsonPropertyName("IsAPIConsumer")]
        public bool IsAPIConsumer { get; set; }

        [JsonPropertyName("IsAPIProvider")]
        public bool IsAPIProvider { get; set; }

        [JsonPropertyName("Logo")]
        public string? Logo { get; set; }

        [JsonPropertyName("Name")]
        public string? Name { get; set; }

        [JsonPropertyName("NationalCode")]
        public string? NationalCode { get; set; }

        [JsonPropertyName("Personality")]
        public int Personality { get; set; }

        [JsonPropertyName("SmallLogo")]
        public string? SmallLogo { get; set; }

        [JsonPropertyName("SupportOfficeDomainName")]
        public string? SupportOfficeDomainName { get; set; }

        [JsonPropertyName("Title")]
        public string? Title { get; set; }

        [JsonPropertyName("Type")]
        public int Type { get; set; }

        [JsonPropertyName("WebSiteAddresses")]
        public Collection<string> WebSiteAddresses { get; } = new();
    }
}
