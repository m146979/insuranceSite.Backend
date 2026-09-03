using InsuranceSite.BackEnd.Services.Fiscal;
using InsuranceSite.BackEnd.Versions.v1.Controllers.Base;
using InsuranceSite.BackEnd.Versions.v1.DTOs.Requests.Fiscal.PolicyDebtorNotice;
using MapsterMapper;

using Microsoft.AspNetCore.Mvc;

namespace InsuranceSite.BackEnd.Versions.v1.Controllers.Fiscal
{
    [Route("api/v{version:apiVersion}/[controller]")]
    [EitAuthorize]
    public class PolicyDebtorNoticeReportController : EitBaseController
    {
        private readonly IPolicyDebtorNoticeReportService _policyDebtorNoticeReportService;

        public PolicyDebtorNoticeReportController(
            IPolicyDebtorNoticeReportService policyDebtorNoticeReportService,
            IMediator mediator,
            IMapper mapper) : base(mediator, mapper)
        {
            _policyDebtorNoticeReportService = policyDebtorNoticeReportService;
        }

        [HttpGet("report/debtor-notice-installments")]
        public Task<IActionResult> GetDebtorNoticeInstallmentsReport(
            [FromQuery] DebtorNoticeInstallmentsReportRequestDto request,
            CancellationToken cancellationToken)
        {
            ArgumentNullException.ThrowIfNull(request);
            if (request.PolicyId == null || request.CustomerId == null || request.DebtorNoticeId == null)
            {
                return Task.FromResult<IActionResult>(new BadRequestObjectResult(new { message = "PolicyId, CustomerId and DebtorNoticeId are required" }));
            }

            return GetDebtorNoticeInstallmentsReportCoreAsync(
                request.PolicyId.Value,
                request.CustomerId.Value,
                request.DebtorNoticeId.Value,
                cancellationToken);
        }

        private async Task<IActionResult> GetDebtorNoticeInstallmentsReportCoreAsync(
            int policyId,
            int customerId,
            int debtorNoticeId,
            CancellationToken cancellationToken)
        {
            return await _policyDebtorNoticeReportService.GetDebtorNoticeInstallmentsReportAsync(
                policyId,
                customerId,
                debtorNoticeId,
                cancellationToken).ConfigureAwait(false);
        }
    }
}
