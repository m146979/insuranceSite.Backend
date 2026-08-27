using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.InsuranceCorps;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.InsuranceCorps;
using InsuranceSite.BackEnd.Versions.v1.Controllers.Base;
using InsuranceSite.BackEnd.Versions.v1.DTOs.Responses.InsuranceCorps;
using MapsterMapper;

using Microsoft.AspNetCore.Mvc;

namespace InsuranceSite.BackEnd.Versions.v1.Controllers.EitUser
{
    [Route("api/v{version:apiVersion}/[controller]")]
    [EitAuthorize]
    internal partial class GlobalController : EitBaseController
    {
        public GlobalController(IMediator mediator, IMapper mapper) : base(mediator, mapper)
        {
        }

        [HttpGet]
        [Route("insurance-corps")]
        public async Task<IActionResult> GetInsuranceCorps(CancellationToken cancellationToken)
        {
            var request = new GlobalInsuranceCorpsRequest();
            var result = await _mediator.Send<List<GlobalInsuranceCorpsResponse>>(request, cancellationToken).ConfigureAwait(false);
            var responseDto = _mapper.Map<List<GlobalInsuranceCorpsResponseDto>>(result);
            return Ok(responseDto);
        }


    }
}

