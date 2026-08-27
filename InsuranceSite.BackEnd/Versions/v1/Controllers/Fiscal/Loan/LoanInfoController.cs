using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Fiscal.Loan.LoanInfo;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Life.LifePolicy;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.Fiscal.Loan.LoanInfo;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.Life.LifePolicy;
using InsuranceSite.BackEnd.Versions.v1.Controllers.Base;
using MapsterMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace InsuranceSite.BackEnd.Versions.v1.Controllers.Fiscal.Loan
{
    [Route("api/v{version:apiVersion}/loan-info")]
    [EitAuthorize]
    internal class LoanInfoController : EitBaseController
    {
        public LoanInfoController(
            IMediator mediator,
            IMapper mapper)
            : base(mediator, mapper)
        {
        }
        [HttpGet]
        public async Task<IActionResult> GetLoanInfo([FromQuery] GetLoanInfoRequest request, CancellationToken cancellationToken)
        {
            var response = await _mediator.Send<GetLoanInfoResponse>(request, cancellationToken).ConfigureAwait(false);
            return Ok(response);
        }
    }
}
