using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Health.PreAuth;
using InsuranceSite.BackEnd.Versions.v1.Controllers.Base;
using InsuranceSite.BackEnd.Versions.v1.DTOs.Requests.Health;
using InsuranceSite.BackEnd.Versions.v1.DTOs.Responses.Health.PreAuth;
using MapsterMapper;

using Microsoft.AspNetCore.Mvc;
using Serilog;

namespace InsuranceSite.BackEnd.Versions.v1.Controllers.CodeList
{
    [Route("api/v{version:apiVersion}/health/pre-auth")]
    [EitAuthorize]
    internal partial class PreAuthController : EitBaseController
    {
        private readonly IPreAuthCountAggregationService _preAuthCountAggregationService;
        public PreAuthController(IMediator mediator, IMapper mapper, IPreAuthCountAggregationService preAuthCountAggregationService) : base(mediator, mapper)
        {
            _preAuthCountAggregationService = preAuthCountAggregationService;
        }

        [HttpPost]
        [Route("inquiry")]
        public async Task<IActionResult> GetPreAuthCount(PreAuthCountRequestDto request, CancellationToken cancellationToken)
        {
            Request.EnableBuffering();

            // Read the raw body
            string rawBody;
            using (var reader = new StreamReader(Request.Body, leaveOpen: true))
            {
                Request.Body.Position = 0; // Ensure we're at the start
                rawBody = await reader.ReadToEndAsync(cancellationToken).ConfigureAwait(false);
            }

            Log.Information("Raw Request Body: '{RawBody}'", rawBody);
            Log.Information("Content-Length: {Length}", Request.ContentLength);
            var response = await _preAuthCountAggregationService.AggregatePreAuthCountsAsync(request, cancellationToken).ConfigureAwait(false);
            var responseDto = _mapper.Map<List<PreAuthCountResponseDto>>(response);
            return Ok(responseDto);
        }

    }
}

