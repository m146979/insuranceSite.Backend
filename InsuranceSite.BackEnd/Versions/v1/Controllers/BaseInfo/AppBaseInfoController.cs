using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.BaseInfo.App;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.BaseInfo.App;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.Codelist.App;
using InsuranceSite.BackEnd.Common.Constants;
using InsuranceSite.BackEnd.Services;
using InsuranceSite.BackEnd.Versions.v1.Controllers.Base;
using InsuranceSite.BackEnd.Versions.v1.DTOs.Requests.BaseInfo.App;
using InsuranceSite.BackEnd.Versions.v1.DTOs.Responses.BaseInfo.App;
using MapsterMapper;

using Microsoft.AspNetCore.Mvc;

namespace InsuranceSite.BackEnd.Versions.v1.Controllers.BaseInfo
{
    [Route("api/v{version:apiVersion}/app/base-info")]
    [EitAuthorize]
    internal class AppBaseInfoController : EitBaseController
    {
        private readonly IBaseInfoServices _baseInfoServices;
        public AppBaseInfoController(IMediator mediator, IMapper mapper, IBaseInfoServices baseInfoServices) : base(mediator, mapper)
        {
            _baseInfoServices = baseInfoServices;
        }

        [HttpGet]
        [Route("apps")]
        public async Task<IActionResult> GetAllApps([FromQuery] int? corpId, CancellationToken cancellationToken)
        {
            var query = new ProviderAppBaseInfoRequest();
            if (corpId.HasValue && corpId.Value > 0)
                query.CorpId = corpId.Value;

            var response = await _mediator.Send<List<ProviderAppBaseInfoResponse>>(query, cancellationToken).ConfigureAwait(false);
            var responseDto = _mapper.Map<List<ProviderAppResponseDto>>(response);
            return Ok(responseDto);
        }

        [HttpGet]
        [Route("apps/all")]
        public async Task<IActionResult> GetAllAppsFull(CancellationToken cancellationToken)
        {
            var query = new AllAppsBaseInfoRequest();
            var response = await _mediator.Send<List<ProviderAppBaseInfoResponse>>(query, cancellationToken).ConfigureAwait(false);
            var responseDto = _mapper.Map<List<ProviderAppResponseDto>>(response);
            return Ok(responseDto);
        }

        [HttpGet]
        [Route("provider-apps")]
        public async Task<IActionResult> GetProviderApps([FromQuery] int? corpId, CancellationToken cancellationToken)
        {
            List<ProviderAppBaseInfoResponse> response = await _baseInfoServices.GetWebApps(corpId, cancellationToken).ConfigureAwait(false);
            var responseDto = _mapper.Map<List<ProviderAppResponseDto>>(response);
            return Ok(responseDto);
        }

        [HttpGet]
        [Route("client-apps/{appId}")]
        public async Task<IActionResult> GetClientApp([FromRoute] int appId, CancellationToken cancellationToken)
        {
            var request = new GetClientAppRequest { AppId = appId };
            var response = await _mediator.Send<ClientAppDetailResponse>(request, cancellationToken).ConfigureAwait(false);
            var responseDto = _mapper.Map<ClientAppDetailResponseDto>(response);
            return Ok(responseDto);
        }

        [HttpPut]
        [Route("client-apps/{appId}")]
        public async Task<IActionResult> EditClientApp(
            [FromRoute] int appId,
            [FromBody] EditClientAppRequestDto requestDto,
            CancellationToken cancellationToken)
        {
            var request = new EditClientAppRequest
            {
                AppId = appId,
                Secret = requestDto.Secret
            };

            var response = await _mediator.Send<ClientAppDetailResponse>(request, cancellationToken).ConfigureAwait(false);
            var responseDto = _mapper.Map<ClientAppDetailResponseDto>(response);
            return Ok(responseDto);
        }

    }
}

