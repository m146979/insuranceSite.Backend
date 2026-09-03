using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Token;
using InsuranceSite.BackEnd.Common.Extensions;
using System.Globalization;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.Token;
using InsuranceSite.BackEnd.Application.Services.Caching;
using InsuranceSite.BackEnd.Common.Messages;
using MediatR;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;


namespace InsuranceSite.BackEnd.Application.NoneAggregateContributors.Handlers.Token
{
    public class TokenRequestHandler : IRequestHandler<TokenRequest, TokenResponse>
    {
        private readonly IConfiguration _configuration;
        private readonly ICacheService _cacheService;
        private readonly IHttpContextAccessor _httpContext;
        private readonly IWebHostEnvironment _environment;

        public TokenRequestHandler(
            IConfiguration configuration,
            ICacheService cacheService,
            IHttpContextAccessor httpContextAccessor,
            IWebHostEnvironment environment)
        {
            _configuration = configuration;
            _cacheService = cacheService;
            _httpContext = httpContextAccessor;
            _environment = environment;
        }

        public Task<TokenResponse> Handle(TokenRequest request, CancellationToken cancellationToken)
        {
            ArgumentNullException.ThrowIfNull(request);
            return HandleCoreAsync(request);
        }

        private async Task<TokenResponse> HandleCoreAsync(TokenRequest request)
        {
            var jwtSettings = _configuration.GetSection("JwtSettings");
            var key = Encoding.UTF8.GetBytes(jwtSettings["Secret"] ?? throw new InvalidOperationException(CommonMessages.MissingJwtSecret));
            var issuer = jwtSettings["Issuer"] ?? throw new InvalidOperationException(CommonMessages.MissingJwtIssuer);
            var audience = jwtSettings["Audience"] ?? throw new InvalidOperationException(CommonMessages.MissingJwtAudience);

            var sessionLifetime = _configuration.GetValue<int>("Authentication:SessionLifetimeMinutes", 60);
            var absoluteExpiration = TimeSpan.FromMinutes(sessionLifetime);
            var expires = DateTime.UtcNow.Add(absoluteExpiration);

            var usernameKey = request.UserName.ToUpperInvariant();
            await _cacheService.GetOrSetAsync($"auth:{usernameKey}", () => Task.FromResult(request.AuthenticationToken), absoluteExpiration).ConfigureAwait(false);
            await _cacheService.GetOrSetAsync($"app:{usernameKey}", () => Task.FromResult(request.AppToken), absoluteExpiration).ConfigureAwait(false);
            await _cacheService.GetOrSetAsync($"perm:{usernameKey}", () => Task.FromResult(request.Features ?? []), absoluteExpiration).ConfigureAwait(false);
            await _cacheService.GetOrSetAsync($"corp:{usernameKey}", () => Task.FromResult(request.CorpId!.Value.ToString(CultureInfo.InvariantCulture)), absoluteExpiration).ConfigureAwait(false);

            var claims = new List<Claim>
        {
            new Claim(JwtRegisteredClaimNames.Sub, request.UserId.ToString()),
            new Claim(JwtRegisteredClaimNames.UniqueName, request.UserName),
            new Claim("corpId", request.CorpId!.Value.ToString(CultureInfo.InvariantCulture)),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new Claim(JwtRegisteredClaimNames.Iat, DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString(CultureInfo.InvariantCulture), ClaimValueTypes.Integer64)
        };
            if (request.CurrentSessionId.HasValue)
                claims.Add(new Claim("session_id", request.CurrentSessionId.Value.ToString(CultureInfo.InvariantCulture)));

            foreach (var role in request.Roles ?? [])
                claims.Add(new Claim(ClaimTypes.Role, role));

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

            var cookieDomain = _configuration["Authentication:CookieDomain"].EmptyToNull();
            var cookieName = _environment.IsDevelopment() ? "JwtToken" : "__Host-JwtToken";

            // SECURITY: HttpOnly=true prevents JS access to the JWT. Secure is set for all
            // non-Development environments (the app is HTTPS-only in Staging/Prod). SameSite=None
            // is required because the SPA is served from a different origin than the API.
            var cookieOptions = new CookieOptions
            {
                HttpOnly = true,
                Secure = !_environment.IsDevelopment(),
                SameSite = _environment.IsDevelopment() ? SameSiteMode.Lax : SameSiteMode.None,
                Expires = expires,
                Path = "/",
                IsEssential = true
            };

            if (!_environment.IsDevelopment() && cookieName.StartsWith("__Host-", StringComparison.Ordinal))
            {
                cookieOptions.Domain = null;
            }
            else
            {
                cookieOptions.Domain = cookieDomain;
            }

            _httpContext.HttpContext!.Response.Cookies.Append(cookieName, tokenString, cookieOptions);

            return new TokenResponse { Token = tokenString };
        }
    }

}
