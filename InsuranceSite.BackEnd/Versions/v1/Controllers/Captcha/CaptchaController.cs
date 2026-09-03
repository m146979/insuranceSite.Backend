using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using System.Security.Cryptography;
using InsuranceSite.BackEnd.Services.Captcha;
using InsuranceSite.BackEnd.Versions.v1.DTOs.Requests.Captcha;
using InsuranceSite.BackEnd.Versions.v1.DTOs.Responses;
using Swashbuckle.AspNetCore.Annotations;


namespace InsuranceSite.BackEnd.Versions.v1.Controllers.Captcha
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [AllowAnonymous]
    public class CaptchaController : Controller
    {
        private readonly CaptchaChallengeStore _captchaChallengeStore;
        private readonly CaptchaSvgGenerator _captchaSvgGenerator;

        public CaptchaController(
            CaptchaChallengeStore captchaChallengeStore,
            CaptchaSvgGenerator captchaSvgGenerator)
        {
            ArgumentNullException.ThrowIfNull(captchaChallengeStore);
            _captchaChallengeStore = captchaChallengeStore;
            ArgumentNullException.ThrowIfNull(captchaSvgGenerator);
            _captchaSvgGenerator = captchaSvgGenerator;
        }

        [HttpGet("/api/auth/challenge")]
        [ResponseCache(Location = ResponseCacheLocation.None, NoStore = true, Duration = 0)]
        [SwaggerIgnore]
        public ActionResult<AuthChallengeResponseDto> AuthChallenge()
        {
            var (text, dataUrl) = _captchaSvgGenerator.Generate();
            var challenge = Convert.ToHexString(RandomNumberGenerator.GetBytes(8));
            var id = Guid.NewGuid().ToString("N");
            _captchaChallengeStore.Create(id, challenge, text);

            return new AuthChallengeResponseDto
            {
                Challenge = challenge,
                Difficulty = 1,
                Id = id,
                DataUrl = dataUrl
            };
        }

        [HttpPost("/api/auth/verify-captcha")]
        [ResponseCache(Location = ResponseCacheLocation.None, NoStore = true, Duration = 0)]
        [SwaggerIgnore]
        public IActionResult VerifyCaptcha([FromBody] VerifyCaptchaRequestDto request)
        {
            ArgumentNullException.ThrowIfNull(request);
            var valid = _captchaChallengeStore.Validate(
                request.Id, request.Challenge, request.CaptchaText, request.Nonce ?? 0, request.Difficulty ?? 0);
            return Ok(new { validate = valid });
        }
    }

}