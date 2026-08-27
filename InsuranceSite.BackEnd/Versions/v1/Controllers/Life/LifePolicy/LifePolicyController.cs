using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Health.PreAuth;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Life.LifePolicy;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.Health.HealthCareFcility;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.Life.LifePolicy;
using InsuranceSite.BackEnd.Versions.v1.Controllers.Base;
using MapsterMapper;
using Microsoft.AspNetCore.Mvc;

namespace InsuranceSite.BackEnd.Versions.v1.Controllers.Life.LifePolicy
{
    [Route("api/v{version:apiVersion}/life-policy")]
    [EitAuthorize]
    internal class LifePolicyController : EitBaseController
    {

        public LifePolicyController(
            IMediator mediator,
            IMapper mapper)
            : base(mediator, mapper)
        {
        }
        [HttpGet("get-policy-info-inquiry-insured-people")]
        public async Task<IActionResult> GetPolicyInfoInquiryInsuredPeople([FromQuery] LifePolicyInfoInquiryInsuredRequest request, CancellationToken cancellationToken)
        {
            var response = await _mediator.Send<LifePolicyInfoInquiryInsuredResponse>(request, cancellationToken).ConfigureAwait(false);
            return Ok(response);
        }
    }
}
