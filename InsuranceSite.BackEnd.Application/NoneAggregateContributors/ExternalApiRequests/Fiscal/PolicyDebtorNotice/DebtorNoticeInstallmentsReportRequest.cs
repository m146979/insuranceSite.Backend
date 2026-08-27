using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Base;
using InsuranceSite.BackEnd.Infrastructure.Annotations;

namespace Application.ExternalApiRequests.Fiscal.PolicyDebtorNotice
{
    [PdfResponse]
    public class DebtorNoticeInstallmentsReportRequest : BaseExternalApiRequest<byte[]>
    {
        [QueryStringParam]
        public int PolicyId { get; set; }

        [QueryStringParam]
        public int CustomerId { get; set; }

        [QueryStringParam]
        public int DebtorNoticeId { get; set; }
    }
}
