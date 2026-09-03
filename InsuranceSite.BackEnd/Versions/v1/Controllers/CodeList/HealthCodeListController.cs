using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Codelist.Health;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.Codelist.Health;
using InsuranceSite.BackEnd.Versions.v1.Controllers.Base;
using InsuranceSite.BackEnd.Versions.v1.DTOs.Requests.Health;
using InsuranceSite.BackEnd.Versions.v1.DTOs.Responses.Codelist;
using MapsterMapper;

using Microsoft.AspNetCore.Mvc;

namespace InsuranceSite.BackEnd.Versions.v1.Controllers.CodeList
{
    [Route("api/v{version:apiVersion}/health/code-list")]
    [EitAuthorize]
    public class HealthCodeListController : EitBaseController
    {
        public HealthCodeListController(IMediator mediator, IMapper mapper) : base(mediator, mapper)
        {
        }

        [HttpGet]
        [Route("illness-type")]
        public async Task<IActionResult> GetillnessTypes([FromQuery] IllnessTypesRequestDto requestDto, CancellationToken cancellationToken)
        {
            var query = _mapper.Map<IllnessTypesRequest>(requestDto);
            var response = await _mediator.Send<List<IllnessTypesResponse>>(query, cancellationToken).ConfigureAwait(false);
            var responseDto = _mapper.Map<List<IllnessTypeResponseDto>>(response);
            return Ok(responseDto);
        }


        [HttpGet]
        [Route("health-status")]
        public async Task<IActionResult> GetHealthStatuses([FromQuery] HealthStatusRequestDto requestDto, CancellationToken cancellationToken)
        {
            var query = _mapper.Map<HealthStatusesRequest>(requestDto);
            var response = await _mediator.Send<List<HealthStatusesResponse>>(query, cancellationToken).ConfigureAwait(false);
            var responseDto = _mapper.Map<List<HealthStatusResponseDto>>(response);
            return Ok(responseDto);
        }
    }
}
