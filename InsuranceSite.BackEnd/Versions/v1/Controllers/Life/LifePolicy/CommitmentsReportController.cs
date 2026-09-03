using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Fiscal.Loan.LoanInfo;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Life.LifePolicy;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.Fiscal.Loan.LoanInfo;
using InsuranceSite.BackEnd.Versions.v1.Controllers.Base;
using MapsterMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace InsuranceSite.BackEnd.Versions.v1.Controllers.Life.LifePolicy
{
    [Route("api/v{version:apiVersion}/commitments-report")]
    [EitAuthorize]
    public class CommitmentsReportController : EitBaseController
    {
        public CommitmentsReportController(
            IMediator mediator,
            IMapper mapper)
            : base(mediator, mapper)
        {
        }
        [HttpGet]
        public async Task<IActionResult> GetReport([FromQuery] GetCommitmentsReportRequest request, CancellationToken cancellationToken)
        {
            var response = await _mediator.Send<byte[]>(request, cancellationToken).ConfigureAwait(false);
            return File(response, "application/pdf", "LifeCommitments.pdf");
        }
    }
}
