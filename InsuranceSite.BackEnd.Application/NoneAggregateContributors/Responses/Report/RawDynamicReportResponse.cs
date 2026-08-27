using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.Report;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Collections.ObjectModel;

namespace InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.DynamicReport
{
    [JsonConverter(typeof(RawDynamicReportResponseConverter))]
    public class RawDynamicReportResponse
    {
        public JsonElement Root { get; set; }
        public Collection<Dictionary<string, JsonElement>> Data { get; } = new();
        public int? Count { get; set; }
    }
}
