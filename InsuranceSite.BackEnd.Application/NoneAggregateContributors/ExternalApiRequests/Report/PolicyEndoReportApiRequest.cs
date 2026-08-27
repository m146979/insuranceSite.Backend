using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Base;
using InsuranceSite.BackEnd.Infrastructure.Annotations;

namespace Application.ExternalApiRequests.Report
{
    [PdfResponse]
    public class PolicyEndoReportApiRequest : BaseExternalApiRequest<byte[]>
    {
        public string ReportUrl { get; set; } = null!;
        [QueryStringParam]
        public string FromPolicyIssuDate { get; set; } = null!;
        [QueryStringParam]
        public string ToPolicyIssuDate { get; set; } = null!;
        [QueryStringParam]
        public string InsuranceLineIds { get; set; } = null!;
        [QueryStringParam]
        public int? ClientAppInfoId { get; set; }
        [QueryStringParam]
        public short? HasCollectionCondition { get; set; }
        [QueryStringParam]
        public string? ReservedKind { get; set; }
    }
}
