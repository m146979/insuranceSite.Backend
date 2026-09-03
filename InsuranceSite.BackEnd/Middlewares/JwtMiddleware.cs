

using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;

using System.IdentityModel.Tokens.Jwt;
using System.Text;
using System.Security.Claims;
using InsuranceSite.BackEnd.Application.Services.Authentication.Interfaces;
using InsuranceSite.BackEnd.Application.Services.Caching;
using Microsoft.IdentityModel.Tokens;



namespace InsuranceSite.BackEnd.WebAPI.Middlewares
{
    internal sealed class JwtMiddleware : IMiddleware
    {
        private readonly IConfiguration _configuration;
        private readonly ICacheService _cacheService;
        private readonly IAuthHeadersAccessor _headersAccessor;

        public JwtMiddleware(
            IConfiguration configuration,
            ICacheService cacheService,
    IAuthHeadersAccessor headersAccessor)
        {
            _configuration = configuration;
            _cacheService = cacheService;
            _headersAccessor = headersAccessor;
        }

        public Task InvokeAsync(HttpContext context, RequestDelegate next)
        {
            ArgumentNullException.ThrowIfNull(context);
            return InvokeCoreAsync(context, next);
        }

        private async Task InvokeCoreAsync(HttpContext context, RequestDelegate next)
        {
            var token = ResolveToken(context);

            if (!string.IsNullOrEmpty(token))
            {
                try
                {
                    var tokenHandler = new JwtSecurityTokenHandler();
                    var jwtSettings = _configuration.GetSection("JwtSettings");
                    var key = Encoding.UTF8.GetBytes(jwtSettings["Secret"]!);

                    tokenHandler.ValidateToken(token, new TokenValidationParameters
                    {
                        ValidateIssuerSigningKey = true,
                        IssuerSigningKey = new SymmetricSecurityKey(key),
                        ValidateIssuer = true,
                        ValidIssuer = jwtSettings["Issuer"],
                        ValidateAudience = true,
                        ValidAudience = jwtSettings["Audience"],
                        ClockSkew = TimeSpan.Zero
                    }, out SecurityToken validatedToken);

                    var jwtToken = (JwtSecurityToken)validatedToken;
                    var username = jwtToken.Claims.First(x => x.Type == "unique_name").Value;
                    var corpId = jwtToken.Claims.First(x => x.Type == "corpId").Value;

                    string keyBase = username.ToUpperInvariant();

                    var authToken = await _cacheService.GetAsync<string?>($"auth:{keyBase}").ConfigureAwait(false);
                    var appToken = await _cacheService.GetAsync<string?>($"app:{keyBase}").ConfigureAwait(false);

                    if (!string.IsNullOrEmpty(authToken)) _headersAccessor.SetAuthenticationToken(authToken);
                    if (!string.IsNullOrEmpty(appToken)) _headersAccessor.SetAppToken(appToken);
                    _headersAccessor.SetCorpId(corpId);

                    var identity = new ClaimsIdentity(
                        jwtToken.Claims,
                        authenticationType: "Jwt",
                        nameType: JwtRegisteredClaimNames.UniqueName,
                        roleType: "role");
                    context.User = new ClaimsPrincipal(identity);
                }
                catch
                {
                    ArgumentNullException.ThrowIfNull(next);
                    // Invalid or expired token — leave User unauthenticated.
                }
            }

            await next(context).ConfigureAwait(false);
        }

        private static string? ResolveToken(HttpContext context)
        {
            var cookieToken = context.Request.Cookies["__Host-JwtToken"]
                ?? context.Request.Cookies["JwtToken"];
            if (!string.IsNullOrWhiteSpace(cookieToken))
                return cookieToken;

            var authorization = context.Request.Headers.Authorization.ToString();
            if (authorization.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
                return authorization["Bearer ".Length..].Trim();

            return null;
        }
    }
}

