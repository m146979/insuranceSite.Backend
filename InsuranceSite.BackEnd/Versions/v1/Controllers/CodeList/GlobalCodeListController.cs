using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Codelist.Ans;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.Codelist;
using InsuranceSite.BackEnd.Versions.v1.Controllers.Base;
using InsuranceSite.BackEnd.Versions.v1.DTOs.Responses.Codelist;
using MapsterMapper;

using Microsoft.AspNetCore.Mvc;

namespace InsuranceSite.BackEnd.Versions.v1.Controllers.CodeList
{
    [Route("api/v{version:apiVersion}/global/code-list")]
    [EitAuthorize]
    internal class GlobalCodeListController : EitBaseController
    {
        public GlobalCodeListController(IMediator mediator, IMapper mapper) : base(mediator, mapper)
        {
        }

        [HttpGet]
        [Route("ans")]
        public async Task<IActionResult> GetAnsCodeList(CancellationToken cancellationToken)
        {
            var query = new AnsCodelistRequest();
            var response = await _mediator.Send<List<AnsCodelistResponse>>(query, cancellationToken).ConfigureAwait(false);
            var responseDto = _mapper.Map<List<AnsCodelistResponseDto>>(response);
            return Ok(responseDto);
        }
    }
}
