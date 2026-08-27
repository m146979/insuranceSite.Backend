using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.InsuranceCorps;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.InsuranceCorps;
using InsuranceSite.BackEnd.Versions.v1.Controllers.Base;
using InsuranceSite.BackEnd.Versions.v1.DTOs.Responses.BaseInfo.Corp;
using MapsterMapper;

using Microsoft.AspNetCore.Mvc;

namespace InsuranceSite.BackEnd.Versions.v1.Controllers.BaseInfo
{
    [Route("api/v{version:apiVersion}/global/base-info")]
    [EitAuthorize]
    internal class GlobalBaseInfoController : EitBaseController
    {
        public GlobalBaseInfoController(IMediator mediator, IMapper mapper) : base(mediator, mapper)
        {
        }

        [HttpGet]
        [Route("corporations")]
        public async Task<IActionResult> GetCorporations(CancellationToken cancellationToken)
        {
            var query = new GetInuranceCorpsRequest();
            var response = await _mediator.Send< List<GetInsuranceCorpsResponse>>(query, cancellationToken).ConfigureAwait(false);
            var responseDto = _mapper.Map<List<CorpsResponseDto>>(response);
            return Ok(responseDto);
        }
    }
}
