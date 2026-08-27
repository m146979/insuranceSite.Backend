using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using InsuranceSite.BackEnd.Services.Captcha;
using InsuranceSite.BackEnd.Versions.v1.DTOs.Requests.Captcha;
using InsuranceSite.BackEnd.Versions.v1.DTOs.Responses;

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
        _captchaChallengeStore = captchaChallengeStore ?? throw new ArgumentNullException(nameof(captchaChallengeStore));
        _captchaSvgGenerator = captchaSvgGenerator ?? throw new ArgumentNullException(nameof(captchaSvgGenerator));
    }

    [HttpGet("/api/auth/challenge")]
    [ResponseCache(Location = ResponseCacheLocation.None, NoStore = true, Duration = 0)]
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
    public IActionResult VerifyCaptcha([FromBody] VerifyCaptchaRequestDto request)
    {
        var valid = _captchaChallengeStore.Validate(
            request.Id, request.Challenge, request.CaptchaText, request.Nonce, request.Difficulty);
        return Ok(new { validate = valid });
    }
}
