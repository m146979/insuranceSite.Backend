

using InsuranceSite.BackEnd.Extensions;
using InsuranceSite.BackEnd.Common.Extensions;
using InsuranceSite.BackEnd.Versions.v1.Controllers.Base;
using InsuranceSite.BackEnd.Versions.v1.DTOs.Requests.Login;
using InsuranceSite.BackEnd.Application.Services.Caching;
using InsuranceSite.BackEnd.Services.Authentication;
using MapsterMapper;
using InsuranceSite.BackEnd.Versions.v1.DTOs.Requests.VerificationToken;
using InsuranceSite.BackEnd.Versions.v1.DTOs.Responses.VerificationToken;

using System.Collections.ObjectModel;
using System.IdentityModel.Tokens.Jwt;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Serilog;
using InsuranceSite.BackEnd.Services.Captcha;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Authentication.Otp;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.Authentication.Otp;
using InsuranceSite.BackEnd.Versions.v1.DTOs.Requests.Auth;
using Microsoft.AspNetCore.Authorization;

namespace InsuranceSite.BackEnd.Versions.v1.Controllers
{
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiController]
    public class AuthenticationController : EitBaseController
    {
        private const string JwtCookieNameConst = "JwtToken";
        private const string HostJwtCookieName = "__Host-JwtToken";
        private const string InvalidOrExpiredTokenMessage = "Invalid or expired token";
        private readonly ILoginService _loginService;
        private readonly ITokenService _tokenService;
        private readonly ICacheService _cacheService;
        private readonly IConfiguration _configuration;
        private readonly IWebHostEnvironment _environment;
        private readonly IAntiforgery _antiforgery;
        private readonly IVerificationTokenService _verificationTokenService;
        private readonly CaptchaChallengeStore _captchaChallengeStore;

        public AuthenticationController(
            ILoginService loginService,
            ITokenService tokenService,
            IMapper mapper,
            IMediator mediator,
            ICacheService cacheService,
            IConfiguration configuration,
            IWebHostEnvironment environment,
            IAntiforgery antiforgery,
            IVerificationTokenService verificationTokenService,
            CaptchaChallengeStore captchaChallengeStore)
            : base(mediator, mapper)
        {
            _loginService = loginService;
            _tokenService = tokenService;
            _cacheService = cacheService;
            _configuration = configuration;
            _environment = environment;
            _antiforgery = antiforgery;
            _verificationTokenService = verificationTokenService;
            ArgumentNullException.ThrowIfNull(captchaChallengeStore);
            _captchaChallengeStore = captchaChallengeStore;
        }

        private CookieOptions GetCsrfCookieOptions(bool isExpiring = false)
        {
            var cookieDomain = _configuration["Authentication:CookieDomain"].EmptyToNull();
            var sessionLifetime = _configuration.GetValue<int>("Authentication:SessionLifetimeMinutes", 60);

            // SECURITY: The XSRF-TOKEN cookie is HttpOnly=false by design â€” the SPA must read it
            // to perform the anti-CSRF double-submit pattern (header token vs cookie token). It is
            // paired with a SameSite=None cookie and the JWT (HttpOnly) so the token itself is never
            // exposed to script reading the auth cookie. Secure is set in all non-Dev environments.
            return new CookieOptions
            {
                HttpOnly = false,
                Secure = !_environment.IsDevelopment(),
                SameSite = _environment.IsDevelopment() ? SameSiteMode.Lax : SameSiteMode.None,
                Path = "/",
                IsEssential = true,
                MaxAge = isExpiring ? TimeSpan.Zero : TimeSpan.FromMinutes(sessionLifetime),
                Expires = isExpiring ? DateTimeOffset.UtcNow.AddDays(-1) : null,
                Domain = cookieDomain
            };
        }

        private CookieOptions GetJwtCookieOptions(bool isExpiring = false)
        {
            var cookieDomain = _configuration["Authentication:CookieDomain"].EmptyToNull();

            // SECURITY: Auth JWT cookie is HttpOnly=true (never readable by JS) and Secure in
            // non-Dev. SameSite=None is required for the cross-origin SPA; CSRF is mitigated by the
            // separate XSRF-TOKEN double-submit check, not by cookie readability.
            return new CookieOptions
            {
                HttpOnly = true,
                Secure = !_environment.IsDevelopment(),
                SameSite = _environment.IsDevelopment() ? SameSiteMode.Lax : SameSiteMode.None,
                Path = "/",
                IsEssential = true,
                Expires = isExpiring ? DateTimeOffset.UtcNow.AddDays(-1) : null,
                Domain = cookieDomain
            };
        }

        private void SetCsrfToken(string token)
        {
            Response.Cookies.Append("XSRF-TOKEN", token, GetCsrfCookieOptions());
        }

        private void ClearAllAuthCookies()
        {
            var csrfCookieNames = new[] { "XSRF-TOKEN", "XSRF-COOKIE", "__Host-XSRF-TOKEN" };
            var jwtCookieNames = new[] { JwtCookieNameConst, HostJwtCookieName };

            foreach (var name in csrfCookieNames)
            {
                Response.Cookies.Delete(name, GetCsrfCookieOptions(isExpiring: true));
            }

            foreach (var name in jwtCookieNames)
            {
                Response.Cookies.Delete(name, GetJwtCookieOptions(isExpiring: true));
            }

            Log.Information("All authentication cookies cleared");
        }

        // CSRF is intentionally disabled: this endpoint ISSUES the anti-forgery token to the SPA
        // (the client cannot yet have a token to send back). It is a read-only GET with no side effects.
        [IgnoreAntiforgeryToken]
        [HttpGet("antiforgery-token")]
        [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
        public IActionResult GetAntiforgeryToken()
        {
            var tokens = _antiforgery.GetAndStoreTokens(HttpContext);
            SetCsrfToken(tokens.RequestToken!);

            Log.Information("New CSRF token generated and stored");

            return Ok(new
            {
                token = tokens.RequestToken,
                headerName = tokens.HeaderName
            });
        }

        [HttpGet("token")]
        public async Task<IActionResult> CheckTokenValidity()
        {
            var cookieToken = Request.Cookies[HostJwtCookieName];
            if (string.IsNullOrEmpty(cookieToken))
                cookieToken = Request.Cookies[JwtCookieNameConst];
            if (string.IsNullOrEmpty(cookieToken))
            {
                Log.Information("No JWT token found in cookies");
                return NoContent();
            }

            try
            {
                var (isValid, userName) = await _tokenService.ValidateTokenAsync(cookieToken).ConfigureAwait(false);
                if (!isValid)
                {
                    Log.Warning(InvalidOrExpiredTokenMessage);
                    return Unauthorized(new { message = InvalidOrExpiredTokenMessage });
                }

                var userDto = await _tokenService.GetCachedUserDtoAsync(userName).ConfigureAwait(false);
                if (userDto == null)
                {
                    return Unauthorized(new { message = InvalidOrExpiredTokenMessage });
                }

                return Ok(userDto);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error checking token validity");
                return BadRequest(new { message = ex.Message });
            }
        }

        // App token acquisition is handled entirely by AppTokenBackgroundService on the backend.
        // The frontend (and client logins in general) must not send an AppToken.
        // LoginService stamps the value from the internal store before calling upstream.
        [HttpPost("login")]
        [EnableRateLimiting("auth")]
        [ModelStateValidation]
        public Task<IActionResult> Login([FromForm] LoginRequestDto request, CancellationToken cancellationToken)
        {
            ArgumentNullException.ThrowIfNull(request);
            if (string.IsNullOrEmpty(request.Username))
            {
                return Task.FromResult<IActionResult>(BadRequest(new { message = "Username is required" }));
            }

            return LoginCoreAsync(request, cancellationToken);
        }

        private async Task<IActionResult> LoginCoreAsync(LoginRequestDto request, CancellationToken cancellationToken)
        {
            var result = await _loginService.LoginAsync(request, cancellationToken).ConfigureAwait(false);

            Log.Information("User {Username} logged in successfully", request.Username);

            return result;
        }

        [HttpGet("check-permission")]
        public async Task<IActionResult> CheckPermission([FromQuery] int permissionId)
        {
            try
            {
                if (_configuration.IsMockModeEnabled())
                    return Ok(true);

                var userName = await GetValidatedUserNameFromCookieAsync().ConfigureAwait(false);
                if (string.IsNullOrEmpty(userName))
                {
                    return Unauthorized(new { message = InvalidOrExpiredTokenMessage });
                }

                var tmpAwait = await _cacheService.GetAsync<List<int>>($"perm:{userName.ToUpperInvariant()}").ConfigureAwait(false) ?? [];
                var permList = tmpAwait;
                var hasPermission = permList.Contains(permissionId);

                Log.Debug("Permission check for user {Username}, permissionId: {PermissionId}, result: {Result}",
                    userName, permissionId, hasPermission);

                return Ok(hasPermission);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error checking permission for permissionId: {PermissionId}", permissionId);
                return Unauthorized(new { message = "Invalid token" });
            }
        }

        [HttpPost("check-permissions")]
        public async Task<IActionResult> CheckPermissions([FromBody] Collection<int> permissionIds)
        {
            try
            {
                if (_configuration.IsMockModeEnabled())
                    return Ok(permissionIds.ToDictionary(id => id, _ => true));

                var userName = await GetValidatedUserNameFromCookieAsync().ConfigureAwait(false);
                if (string.IsNullOrEmpty(userName))
                {
                    ArgumentNullException.ThrowIfNull(permissionIds);
                    return Unauthorized(new { message = InvalidOrExpiredTokenMessage });
                }

                var tmpAwait = await _cacheService.GetAsync<List<int>>($"perm:{userName.ToUpperInvariant()}").ConfigureAwait(false) ?? [];
                var permList = tmpAwait;
                var result = permissionIds.ToDictionary(id => id, id => permList.Contains(id));

                Log.Debug("Bulk permission check for user {Username}, checked {Count} permissions",
                    userName, permissionIds.Count);

                return Ok(result);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error checking bulk permissions");
                return Unauthorized(new { message = "Invalid token" });
            }
        }

        [HttpPost("logout")]
        [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
        public IActionResult Logout()
        {
            try
            {
                var cookieToken = Request.Cookies[HostJwtCookieName];
                if (string.IsNullOrEmpty(cookieToken))
                {
                    cookieToken = Request.Cookies[JwtCookieNameConst];
                }

                if (!string.IsNullOrEmpty(cookieToken))
                {
                    try
                    {
                        var handler = new JwtSecurityTokenHandler();
                        var jwtToken = handler.ReadJwtToken(cookieToken);
                        var userName = jwtToken.Claims.FirstOrDefault(c => c.Type == JwtRegisteredClaimNames.UniqueName)?.Value;

                        if (!string.IsNullOrEmpty(userName))
                        {
                            var usernameKey = userName.ToUpperInvariant();
                            _cacheService.Remove($"auth:{usernameKey}");
                            _cacheService.Remove($"app:{usernameKey}");
                            _cacheService.Remove($"perm:{usernameKey}");
                            _cacheService.Remove($"corp:{usernameKey}");
                            Log.Information("User {Username} cache cleared", userName);
                        }
                    }
                    catch (Exception ex)
                    {
                        Log.Warning(ex, "Error clearing cache during logout");
                    }
                }

                ClearAllAuthCookies();

                Log.Information("User logged out successfully, all cookies cleared");

                return Ok(new { message = "Logged out successfully" });
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error during logout");
                return Ok(new { message = "Logged out with warnings" });
            }
        }

        // CSRF intentionally disabled: read-only token-refresh endpoint (idempotent GET). The token
        // being refreshed is the very thing CSRF would require, so it is exempt by design.
        [IgnoreAntiforgeryToken]
        [HttpGet("refresh-csrf")]
        [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
        public IActionResult RefreshCsrfToken()
        {
            var tokens = _antiforgery.GetAndStoreTokens(HttpContext);
            SetCsrfToken(tokens.RequestToken!);

            Log.Information("CSRF token refreshed");

            return Ok(new
            {
                token = tokens.RequestToken,
                headerName = tokens.HeaderName,
                timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds()
            });
        }

        private async Task<string?> GetValidatedUserNameFromCookieAsync()
        {
            var cookieToken = Request.Cookies[HostJwtCookieName];
            if (string.IsNullOrEmpty(cookieToken))
                cookieToken = Request.Cookies[JwtCookieNameConst];
            if (string.IsNullOrEmpty(cookieToken))
                return null;

            var (isValid, userName) = await _tokenService.ValidateTokenAsync(cookieToken).ConfigureAwait(false);
            return isValid ? userName : null;
        }

        // CSRF intentionally disabled: anonymous pre-authentication endpoint. No auth/session cookie
        // exists yet, so there is nothing to forge. Abuse is bounded by the "otp-send-by-ip" rate limiter.
        [IgnoreAntiforgeryToken]
        [EnableRateLimiting("otp-send-by-ip")]
        [HttpPost("common/verification-token")]
        public Task<IActionResult> SendVerificationToken(
            [FromBody] VerificationTokenRequestDto request,
            CancellationToken cancellationToken)
        {
            if (string.IsNullOrEmpty(request.UserName) || string.IsNullOrEmpty(request.CellPhoneNumber))
            {
                ArgumentNullException.ThrowIfNull(request);
                return Task.FromResult<IActionResult>(BadRequest(new { message = "Username and phone number are required" }));
            }

            return SendVerificationTokenCoreAsync(request, cancellationToken);
        }

        private async Task<IActionResult> SendVerificationTokenCoreAsync(
            VerificationTokenRequestDto request,
            CancellationToken cancellationToken)
        {
            return await _verificationTokenService.SendVerificationTokenAsync(request, cancellationToken).ConfigureAwait(false);
        }

        // CSRF intentionally disabled: anonymous pre-authentication endpoint (no session yet). Bounded
        // by the "otp-verify" rate limiter.
        [IgnoreAntiforgeryToken]
        [EnableRateLimiting("otp-verify")]
        [HttpPost("common/verification-token/confirmation")]
        public async Task<IActionResult> ConfirmVerificationToken(
            [FromBody] VerificationTokenConfirmationRequestDto request,
            CancellationToken cancellationToken)
        {
            if (string.IsNullOrEmpty(request.UserName) || string.IsNullOrEmpty(request.Token))
            {
                return BadRequest(new { message = "Username and token are required" });
            }

            return await _verificationTokenService.ConfirmVerificationTokenAsync(request, cancellationToken).ConfigureAwait(false);
        }

        [AllowAnonymous]
        // CSRF intentionally disabled: anonymous login-OTP endpoint before any session exists. Guarded
        // by the captcha challenge (validated above) and the "otp-send-by-ip" rate limiter.
        [IgnoreAntiforgeryToken]
        [EnableRateLimiting("otp-send-by-ip")]
        [HttpPost("/api/auth/sendOtp")]
        public Task<IActionResult> SendOtp([FromBody] SendOtpAuthRequestDto request, CancellationToken cancellationToken)
        {
            ArgumentNullException.ThrowIfNull(request);
            return SendOtpCoreAsync(request, cancellationToken);
        }

        private async Task<IActionResult> SendOtpCoreAsync(SendOtpAuthRequestDto request, CancellationToken cancellationToken)
        {
            try
            {
                var captchaValid = _captchaChallengeStore.Validate(
                    request.VerifyCaptcha.Id,
                    request.VerifyCaptcha.Challenge,
                    request.FormData.CaptchaText ?? string.Empty,
                    request.VerifyCaptcha.Nonce ?? 0,
                    difficulty: 1);

                if (!captchaValid)
                {
                    return Ok(new { validate = false, message = "Invalid captcha..." });
                }

                var mobile = request.FormData.Mobile ?? string.Empty;

                await _mediator.Send(new SendOtpToUserRequest
                {
                    UserName = ResolveUserName(request.FormData),
                    CellPhoneNumber = mobile
                }, cancellationToken).ConfigureAwait(false);

                return Ok(new { validate = true, mobile, expiresInSeconds = 120 });
            }
            catch (Exception ex)
            {
                Log.Error(ex, "SendOtp failed");
                return Ok(new { validate = false, message = "Failed to send OTP" });
            }
        }

        [AllowAnonymous]
        // CSRF intentionally disabled: anonymous OTP-verify endpoint before any session exists. Bounded
        // by the "otp-verify" rate limiter.
        [IgnoreAntiforgeryToken]
        [EnableRateLimiting("otp-verify")]
        [HttpPost("/api/auth/verifyOtp")]
        public Task<IActionResult> VerifyOtp([FromBody] VerifyOtpAuthRequestDto request, CancellationToken cancellationToken)
        {
            ArgumentNullException.ThrowIfNull(request);
            return VerifyOtpCoreAsync(request, cancellationToken);
        }

        private async Task<IActionResult> VerifyOtpCoreAsync(VerifyOtpAuthRequestDto request, CancellationToken cancellationToken)
        {
            try
            {
                var result = await _mediator.Send<VerifyUserOtpCodeResponse>(new VerifyUserOtpCodeRequest
                {
                    UserName = ResolveUserName(request),
                    OtpCodeToVerify = request.Otp
                }, cancellationToken).ConfigureAwait(false);

                if (!result.Value)
                {
                    return Ok(new { verifiedOTP = false, message = "faild" });
                }

                return Ok(new { verifiedOTP = true, message = "success", user = BuildUser(request) });
            }
            catch (Exception ex)
            {
                Log.Error(ex, "VerifyOtp failed");
                return Ok(new { verifiedOTP = false, message = "faild" });
            }
        }

        private static string ResolveUserName(LoginFormDto form) =>
            form.NationalCode ?? form.NationalId ?? form.FidaCode ?? "unknown";

        private static object BuildUser(LoginFormDto form)
        {
            var identity = ResolveUserName(form);
            var id = identity.GetHashCode() & 0x7FFFFFFF;
            return new { id, fullName = identity };
        }
    }
}
