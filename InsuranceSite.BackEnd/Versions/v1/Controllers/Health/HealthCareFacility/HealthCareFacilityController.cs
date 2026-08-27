using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.EitUsers;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Health.PreAuth;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.InsuranceCorps;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.BaseInfo.EitUsers;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.Health.HealthCareFcility;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.InsuranceCorps;

using InsuranceSite.BackEnd.Application.Services;
using InsuranceSite.BackEnd.Versions.v1.Controllers.Base;
using InsuranceSite.BackEnd.Versions.v1.DTOs.Requests.EitUsers.UserMap;
using MapsterMapper;

using Microsoft.AspNetCore.Mvc;

namespace InsuranceSite.BackEnd.Versions.v1.Controllers.Health.HealthCareFacility
{
    [Route("api/v{version:apiVersion}/[controller]")]
    [EitAuthorize]
    internal class HealthCareFacilityController : EitBaseController
    {
        private readonly IHealthCareFacilityUserService _healthCareFacilityUserService;

        public HealthCareFacilityController(
            IMediator mediator,
            IMapper mapper,
            IHealthCareFacilityUserService healthCareFacilityUserService)
            : base(mediator, mapper)
        {
            ArgumentNullException.ThrowIfNull(healthCareFacilityUserService);
            _healthCareFacilityUserService = healthCareFacilityUserService;
        }

        [HttpGet]
        public async Task<IActionResult> List([FromQuery] int corpId, CancellationToken cancellationToken)
        {
            var request = new HealthCareFacilitiesRequest(corpId);
            var facilities = await _mediator.Send<List<HealthCareFacilityResponse>>(request, cancellationToken).ConfigureAwait(false);
            return Ok(facilities);
        }

        [HttpGet("users")]
        public async Task<IActionResult> Users([FromQuery] int mcCorpId, [FromQuery] int mcId, CancellationToken cancellationToken)
        {
            var request = new HealthCareFacilityUsersRequest(mcCorpId, mcId);
            var users = await _mediator.Send<List<HealthCareFacilityUserResponse>>(request, cancellationToken).ConfigureAwait(false);
            var usersList = users.Where(u => u.IsActive == 1).ToList();

            var corpDetailQuery = new GetInuranceCorpsRequest
            {
                CustomFilter = c => c.Id == mcCorpId
            };
            var corpInfoList = await _mediator.Send<List<GetInsuranceCorpsResponse>>(corpDetailQuery, cancellationToken).ConfigureAwait(false);
            var corpInfo = corpInfoList.FirstOrDefault();
            var corpName = corpInfo?.Caption ?? "Ø´Ø±Ú©Øª Ù†Ø§Ù…Ø´Ø®Øµ";

            var mobileNumberTasks = usersList.Select(user => new HealthCareFacilityUserSimpleResponse
            {
                UserId = user.UserId,
                UserName = user.UserName ?? string.Empty,
                MobileNo = user.CellphoneNumber!,
                CorpName = corpName
            });

            var response = mobileNumberTasks.ToList();

            return Ok(response);
        }

        [HttpPost("{mcId}/users/{userId}/password-recovery-token")]
        public async Task<IActionResult> SendPasswordRecoveryToken(
            [FromRoute] int mcId,
            [FromRoute] int userId,
            [FromQuery] int mcCorpId,
            [FromQuery] string userName,
            CancellationToken cancellationToken)
        {
            await _healthCareFacilityUserService.SendPasswordRecoveryTokenAsync(mcCorpId, mcId, userId, userName, cancellationToken).ConfigureAwait(false);
            return Ok(new { message = "Ú©Ø¯ Ø¨Ø§Ø²ÛŒØ§Ø¨ÛŒ Ø±Ù…Ø² Ø¹Ø¨ÙˆØ± Ø¨Ø§ Ù…ÙˆÙÙ‚ÛŒØª Ø§Ø±Ø³Ø§Ù„ Ø´Ø¯." });
        }

        [HttpPost("{mcId}/users/{userId}/user-maps")]
        public async Task<IActionResult> PostUserMap(
            [FromRoute] int mcId,
            [FromRoute] int userId,
            [FromQuery] int mcCorpId,
            [FromBody] UserMapSubmissionRequestDto requestDto,
            CancellationToken cancellationToken)
        {
            var result = await _healthCareFacilityUserService.AddUserMapAsync(mcCorpId, mcId, userId, requestDto, cancellationToken).ConfigureAwait(false);
            return Ok(result);
        }

        [HttpPut("{mcId}/users/{userId}/user-maps/{userMapId}")]
        public async Task<IActionResult> UpdateUserMap(
            [FromRoute] int mcId,
            [FromRoute] int userId,
            [FromRoute] int userMapId,
            [FromQuery] int mcCorpId,
            [FromBody] UserMapUpdateRequestDto requestDto,
            CancellationToken cancellationToken)
        {
            var result = await _healthCareFacilityUserService.UpdateUserMapAsync(mcCorpId, mcId, userId, userMapId, requestDto, cancellationToken).ConfigureAwait(false);
            return Ok(result);
        }

        [HttpGet("{mcId}/users/{userId}/user-maps")]
        public async Task<IActionResult> GetUserMaps(
            [FromRoute] int mcId,
            [FromRoute] int userId,
            [FromQuery] int mcCorpId,
            [FromQuery] string userName,
            CancellationToken cancellationToken)
        {
            var result = await _healthCareFacilityUserService.GetUserMapsAsync(mcCorpId, mcId, userId, userName, cancellationToken).ConfigureAwait(false);
            return Ok(result);
        }
    }
}

