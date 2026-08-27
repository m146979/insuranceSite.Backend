
using InsuranceSite.BackEnd.Versions.v1.Controllers.Base;
using InsuranceSite.BackEnd.Application.Services.Authentication.Interfaces;
using InsuranceSite.BackEnd.Versions.v1.DTOs.Requests.EitUsers;
using InsuranceSite.BackEnd.Versions.v1.DTOs.Requests.EitUsers.UserMap;
using InsuranceSite.BackEnd.Versions.v1.DTOs.Responses.EitUsers;
using MapsterMapper;
using InsuranceSite.BackEnd.Common.Messages;

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace InsuranceSite.BackEnd.Versions.v1.Controllers.EitUser
{
    [Route("api/v{version:apiVersion}/[controller]")]
    [EitAuthorize]
    internal class UserController : EitBaseController
    {
        private readonly IUserService _userService;
        private readonly IAuthHeadersAccessor _authHeadersAccessor;

        public UserController(
            IUserService userService,
            IAuthHeadersAccessor authHeadersAccessor,
            IMediator mediator,
            IMapper mapper) : base(mediator, mapper) {
            ArgumentNullException.ThrowIfNull(userService);
            _userService = userService;
            ArgumentNullException.ThrowIfNull(authHeadersAccessor);
            _authHeadersAccessor = authHeadersAccessor;
        }

        private bool TryResolveCorpId(out short corpId) {
            corpId = default;
            var corpIdStr = _authHeadersAccessor.GetCorpId();
            return !string.IsNullOrWhiteSpace(corpIdStr) && short.TryParse(corpIdStr, out corpId);
        }

        [HttpPost("{userId}/password-recovery-token")]
        public async Task SendPasswordRecovery(int userId, string userName, CancellationToken cancellationToken) {
            var userInfo = await _userService.GetApiUserInfo(userId, cancellationToken).ConfigureAwait(false);
            if (string.IsNullOrEmpty(userInfo.MobileNo))
                throw new BadHttpRequestException("Ø´Ù…Ø§Ø±Ù‡ ØªÙ„ÙÙ† Ù‡Ù…Ø±Ø§Ù‡ Ú©Ø§Ø±Ø¨Ø± Ø¨Ø±Ø§ÛŒ Ø¨Ø§Ø²ÛŒØ§Ø¨ÛŒ Ø±Ù…Ø² Ø¹Ø¨ÙˆØ± Ø«Ø¨Øª Ù†Ø´Ø¯Ù‡ Ø§Ø³Øª.");
            await _userService.SendPasswordOtpRecovery(userName, userInfo.MobileNo, cancellationToken).ConfigureAwait(false);
        }

        [HttpGet("{userId}")]
        public async Task<IActionResult> GetEitUserInfo(
            int userId,
            [FromQuery] byte? appInfoId,
            CancellationToken cancellationToken) {
            if (!TryResolveCorpId(out var corpId))
                return BadRequest("Invalid Corp ID");

            var response = await _userService.GetUserInfoAsync(userId, corpId, appInfoId, cancellationToken).ConfigureAwait(false);
            return response != null ? Ok(response) : NotFound(CommonMessages.UserNotFoundOnInsuranceCorp);
        }

        [HttpGet]
        public async Task<IActionResult> GetUsers(CancellationToken cancellationToken) {
            if (!TryResolveCorpId(out var corpId))
                return BadRequest("Invalid Corp ID");

            var users = await _userService.GetAllUsersAsync(corpId, cancellationToken).ConfigureAwait(false);
            return users.Count > 0 ? Ok(users) : NotFound(CommonMessages.NoEitUsersFound);
        }

        [HttpPut("password")]
        [EnableRateLimiting("password-change")]
        public async Task<IActionResult> ChangePassword(ChangePasswordRequestDto request, CancellationToken cancellationToken) {
            await _userService.ChangeUserPasswordAsync(request, cancellationToken).ConfigureAwait(false);
            return Ok();
        }

        [HttpPost]
        public async Task<IActionResult> CreateUser(CreateUserRequestDto request, CancellationToken cancellationToken) {
            var result = await _userService.CreateUserAsync(request, cancellationToken).ConfigureAwait(false);
            return Ok(result);
        }

        [HttpGet("kinds")]
        public async Task<IActionResult> GetUserKinds([FromQuery] UserKindsRequestDto requestDto, CancellationToken cancellationToken) {
            var response = await _userService.GetUserKindsAsync(requestDto, cancellationToken).ConfigureAwait(false);
            return Ok(response);
        }

        [HttpPost("{userId}/user-maps")]
        public async Task<IActionResult> PostUserMap([FromRoute] int userId, UserMapSubmissionRequestDto requestDto, CancellationToken cancellationToken) {
            if (!TryResolveCorpId(out var corpId))
                return BadRequest("Invalid Corp ID");

            var result = await _userService.AddUserMapAsync(userId, corpId, requestDto, cancellationToken).ConfigureAwait(false);
            return Ok(result);
        }

        [HttpPut("{userId}/user-maps/{userMapId}")]
        public async Task<IActionResult> UpdateUserMap([FromRoute] int userId, [FromRoute] int userMapId, UserMapUpdateRequestDto requestDto, CancellationToken cancellationToken) {
            if (!TryResolveCorpId(out var corpId))
                return BadRequest("Invalid Corp ID");

            var result = await _userService.UpdateUserMapAsync(userId, userMapId, corpId, requestDto, cancellationToken).ConfigureAwait(false);
            return Ok(result);
        }

        [HttpGet("{userId}/user-maps")]
        public async Task<IActionResult> GetUserMaps([FromRoute] int userId, [FromQuery] string userName, CancellationToken cancellationToken) {
            if (!TryResolveCorpId(out var corpId))
                return BadRequest("Invalid Corp ID");

            var response = await _userService.GetUserMapsAsync(userId, userName, corpId, cancellationToken).ConfigureAwait(false);
            return Ok(response);
        }

        [HttpPost("{username}/otp")]
        [EnableRateLimiting("otp-send-by-ip")]
        public async Task<IActionResult> SendOtp([FromRoute] string username, [FromBody] SendOtpRequestDto request, CancellationToken cancellationToken) {
            ArgumentNullException.ThrowIfNull(request);
            if (username != request.UserName)
                return BadRequest("Username mismatch between route and body");

            await _userService.SendOtpToUserAsync(request, cancellationToken).ConfigureAwait(false);
            return Ok(new { message = "OTP sent successfully" });
        }

        [HttpPut("{username}")]
        [EnableRateLimiting("otp-verify")]
        public async Task<IActionResult> UpdateUserWithOtpVerification(
            [FromRoute] string username,
            [FromBody] UserUpdateWithOtpDto request,
            CancellationToken cancellationToken) {
                ArgumentNullException.ThrowIfNull(request);
            if (username != request.UserName)
                return BadRequest("Username in route must match username in request body");

            var result = await _userService.VerifyOtpAndUpdateUserAsync(request, cancellationToken).ConfigureAwait(false);
            return Ok(result);
        }

        [HttpGet("{username}/auth-log")]
        [ProducesResponseType(typeof(List<SessionResponseDto>), 200)]
        public async Task<IActionResult> GetAuthenticationLogHistory([FromRoute] string username, CancellationToken cancellationToken) {
            var sessions = await _userService.GetAuthenticationLogHistoryAsync(username, cancellationToken).ConfigureAwait(false);
            return Ok(sessions);
        }
    }
}


