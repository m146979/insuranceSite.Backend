using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Token;
using System.Globalization;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.Token;

using InsuranceSite.BackEnd.Common.Messages;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.IdentityModel.Tokens;



namespace InsuranceSite.BackEnd.Infrastructure.Mock;

public interface ILoginFlowMockService
{
    TokenResponse CreateTokenResponse(TokenRequest request);
    TokenValidationResponse ValidateToken(TokenValidationRequest request);
}

public class LoginFlowMockService : ILoginFlowMockService
{
    private readonly IConfiguration _configuration;
    private readonly ICacheService _cacheService;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly IWebHostEnvironment _environment;
    private readonly ILogger<LoginFlowMockService> _logger;

    public LoginFlowMockService(
        IConfiguration configuration,
        ICacheService cacheService,
        IHttpContextAccessor httpContextAccessor,
        IWebHostEnvironment environment,
        ILogger<LoginFlowMockService> logger)
    {
        _configuration = configuration;
        _cacheService = cacheService;
        _httpContextAccessor = httpContextAccessor;
        _environment = environment;
        _logger = logger;
    }

    public TokenResponse CreateTokenResponse(TokenRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);
        var jwtSettings = _configuration.GetSection("JwtSettings");
        var key = Encoding.UTF8.GetBytes(jwtSettings["Secret"] ?? throw new InvalidOperationException(CommonMessages.MissingJwtSecret));
        var issuer = jwtSettings["Issuer"] ?? throw new InvalidOperationException(CommonMessages.MissingJwtIssuer);
        var audience = jwtSettings["Audience"] ?? throw new InvalidOperationException(CommonMessages.MissingJwtAudience);

        var sessionLifetime = _configuration.GetValue<int>("Authentication:SessionLifetimeMinutes", 60);
        var absoluteExpiration = TimeSpan.FromMinutes(sessionLifetime);
        var expires = DateTime.UtcNow.Add(absoluteExpiration);

        var usernameKey = request.UserName.ToUpperInvariant();
        _cacheService.GetOrSetAsync($"auth:{usernameKey}", () => Task.FromResult(request.AuthenticationToken), absoluteExpiration)
            .GetAwaiter().GetResult();
        _cacheService.GetOrSetAsync($"app:{usernameKey}", () => Task.FromResult(request.AppToken), absoluteExpiration)
            .GetAwaiter().GetResult();
        _cacheService.GetOrSetAsync($"perm:{usernameKey}", () => Task.FromResult(request.Features ?? []), absoluteExpiration)
            .GetAwaiter().GetResult();
        _cacheService.GetOrSetAsync($"corp:{usernameKey}", () => Task.FromResult(request.CorpId?.ToString(CultureInfo.InvariantCulture) ?? string.Empty), absoluteExpiration)
            .GetAwaiter().GetResult();

        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, request.UserId.ToString()),
            new(JwtRegisteredClaimNames.UniqueName, request.UserName),
            new("corpId", request.CorpId?.ToString(CultureInfo.InvariantCulture) ?? string.Empty),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new(JwtRegisteredClaimNames.Iat, DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString(CultureInfo.InvariantCulture), ClaimValueTypes.Integer64)
        };

        if (request.CurrentSessionId.HasValue)
            claims.Add(new Claim("session_id", request.CurrentSessionId.Value.ToString(CultureInfo.InvariantCulture)));

        foreach (var role in request.Roles ?? [])
            claims.Add(new Claim(ClaimTypes.Role, role));

        ArgumentNullException.ThrowIfNull(request);
        var tokenHandler = new JwtSecurityTokenHandler();
        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            Expires = expires,
            Issuer = issuer,
            Audience = audience,
            SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
        };

        var token = tokenHandler.CreateToken(tokenDescriptor);
        var tokenString = tokenHandler.WriteToken(token);

        var httpContext = _httpContextAccessor.HttpContext;
        if (httpContext != null)
        {
            var cookieDomain = _configuration["Authentication:CookieDomain"];
            var cookieName = _environment.IsDevelopment() ? "JwtToken" : "__Host-JwtToken";

            // SECURITY: Mock-mode JWT cookie is HttpOnly=true and Secure in non-Development, mirroring
            // the real LoginService. CSRF is mitigated by the XSRF-TOKEN double-submit check.
            var cookieOptions = new CookieOptions
            {
                HttpOnly = true,
                Secure = !_environment.IsDevelopment(),
                SameSite = _environment.IsDevelopment() ? SameSiteMode.Lax : SameSiteMode.None,
                Expires = expires,
                Path = "/",
                IsEssential = true,
                Domain = !_environment.IsDevelopment() && cookieName.StartsWith("__Host-", StringComparison.Ordinal) ? null : cookieDomain
            };

            httpContext.Response.Cookies.Append(cookieName, tokenString, cookieOptions);
        }

        _logger.LogDebug("MockMode: issued mock JWT for user {UserName}", request.UserName);
        return new TokenResponse { Token = tokenString };
    }

    public TokenValidationResponse ValidateToken(TokenValidationRequest request)
    {
        var jwtSettings = _configuration.GetSection("JwtSettings");
        var secret = jwtSettings["Secret"];
        var issuer = jwtSettings["Issuer"];
        var audience = jwtSettings["Audience"];

        var tokenHandler = new JwtSecurityTokenHandler();
        var validationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = issuer,
            ValidateAudience = true,
            ValidAudience = audience,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret!)),
            ValidateLifetime = true,
            ClockSkew = TimeSpan.FromMinutes(1)
        };

        tokenHandler.ValidateToken(request.Token, validationParameters, out SecurityToken validatedToken);
        _logger.LogDebug("MockMode: validated mock JWT");
        return new TokenValidationResponse { Token = validatedToken };
    }
}