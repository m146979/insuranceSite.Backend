using InsuranceSite.BackEnd.Services.Fiscal;
using InsuranceSite.BackEnd.Versions.v1.Controllers.Base;
using InsuranceSite.BackEnd.Versions.v1.DTOs.Requests.Fiscal.PolicyDebtorNotice;
using MapsterMapper;

using Microsoft.AspNetCore.Mvc;

namespace InsuranceSite.BackEnd.Versions.v1.Controllers.Fiscal
{
    [Route("api/v{version:apiVersion}/[controller]")]
    [EitAuthorize]
    internal class PolicyDebtorNoticeReportController : EitBaseController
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
        public async Task<IActionResult> GetDebtorNoticeInstallmentsReport(
            [FromQuery] DebtorNoticeInstallmentsReportRequestDto request,
            CancellationToken cancellationToken)
        {
            ArgumentNullException.ThrowIfNull(request);
            if (request.PolicyId == null || request.CustomerId == null || request.DebtorNoticeId == null)
            {
                return new BadRequestObjectResult(new { message = "PolicyId, CustomerId and DebtorNoticeId are required" });
            }

            return await _policyDebtorNoticeReportService.GetDebtorNoticeInstallmentsReportAsync(
                request.PolicyId.Value,
                request.CustomerId.Value,
                request.DebtorNoticeId.Value,
                cancellationToken).ConfigureAwait(false);
        }
    }
}
