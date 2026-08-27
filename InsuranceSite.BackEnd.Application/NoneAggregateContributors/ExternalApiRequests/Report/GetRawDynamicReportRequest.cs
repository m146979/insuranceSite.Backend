using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Base;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.DynamicReport;
using InsuranceSite.BackEnd.Infrastructure.Annotations;

namespace InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.DynamicReport
{
    public class GetRawDynamicReportRequest : BaseExternalApiRequest<RawDynamicReportResponse>, IDynamicExternalApiRequest
    {
        public string ApiUrl { get; set; } = null!;
        public string HttpMethod { get; set; } = "GET";
        public Dictionary<string, string> QueryParameters { get; } = new(StringComparer.OrdinalIgnoreCase);
        public Dictionary<string, string> HeaderParameters { get; } = new(StringComparer.OrdinalIgnoreCase);
        public Dictionary<string, string> RouteParameters { get; } = new(StringComparer.OrdinalIgnoreCase);
        public Dictionary<string, object> BodyParameters { get; } = new(StringComparer.OrdinalIgnoreCase);
        public Dictionary<string, string> ODataParameters { get; } = new(StringComparer.OrdinalIgnoreCase);
    }
}
