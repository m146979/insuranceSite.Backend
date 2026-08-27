using Application.ExternalApiRequests.Fiscal.PolicyDebtorNotice;
using InsuranceSite.BackEnd.Services.Fiscal;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace InsuranceSite.BackEnd.Services.Fiscal
{
    internal sealed class PolicyDebtorNoticeReportService : IPolicyDebtorNoticeReportService
    {
        private readonly IMediator _mediator;
        private readonly ILogger<PolicyDebtorNoticeReportService> _logger;

        public PolicyDebtorNoticeReportService(
            IMediator mediator,
            ILogger<PolicyDebtorNoticeReportService> logger)
        {
            _mediator = mediator;
            _logger = logger;
        }

        public async Task<IActionResult> GetDebtorNoticeInstallmentsReportAsync(
            int policyId,
            int customerId,
            int debtorNoticeId,
            CancellationToken cancellationToken)
        {
            try
            {
                var request = new DebtorNoticeInstallmentsReportRequest
                {
                    PolicyId = policyId,
                    CustomerId = customerId,
                    DebtorNoticeId = debtorNoticeId
                };

                var reportBytes = await _mediator.Send<byte[]>(request, cancellationToken).ConfigureAwait(false);

                if (reportBytes == null || reportBytes.Length == 0)
                {
                    return new NotFoundObjectResult(new { message = "Report not found" });
                }

                return new FileContentResult(reportBytes, "application/pdf");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to generate debtor notice installments report for PolicyId={PolicyId}, CustomerId={CustomerId}, DebtorNoticeId={DebtorNoticeId}", policyId, customerId, debtorNoticeId);
                return new ObjectResult(new { message = "Failed to generate debtor notice installments report" })
                {
                    StatusCode = StatusCodes.Status500InternalServerError
                };
            }
        }
    }
}

