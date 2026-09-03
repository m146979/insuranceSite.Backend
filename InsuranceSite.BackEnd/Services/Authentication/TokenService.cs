using System.IdentityModel.Tokens.Jwt;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Token;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.Login;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.Token;
using InsuranceSite.BackEnd.Application.Services.Caching;
using InsuranceSite.BackEnd.Versions.v1.DTOs.Responses.Login;
using MapsterMapper;
using MediatR;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;

namespace InsuranceSite.BackEnd.Services.Authentication
{
    internal class TokenService : ITokenService
    {
        private readonly ICacheService _cacheService;
        private readonly IConfiguration _configuration;
        private readonly ILogger<TokenService> _logger;

        public TokenService(
            ICacheService cacheService,
            IConfiguration configuration,
            IMediator mediator,
            IMapper mapper,
            ILogger<TokenService> logger)
        {
            _cacheService = cacheService;
            _configuration = configuration;
            _logger = logger;
        }

        public Task<(bool IsValid, string? UserName)> ValidateTokenAsync(string token)
        {
            if (string.IsNullOrEmpty(token))
                return Task.FromResult<(bool, string?)>((false, null));

            try
            {
                var handler = new JwtSecurityTokenHandler();
                // Keep the original JWT claim types (e.g. "unique_name"); the default inbound
                // mapping would rename them to ClaimTypes.* and break FindFirst lookups below.
                handler.MapInboundClaims = false;
                var jwtSettings = _configuration.GetSection("JwtSettings");
                var key = System.Text.Encoding.UTF8.GetBytes(jwtSettings["Secret"]!);

                var parameters = new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(key),
                    ValidateIssuer = true,
                    ValidIssuer = jwtSettings["Issuer"],
                    ValidateAudience = true,
                    ValidAudience = jwtSettings["Audience"],
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.FromMinutes(1)
                };

                var principal = handler.ValidateToken(token, parameters, out _);
                var userName = principal.FindFirst(JwtRegisteredClaimNames.UniqueName)?.Value;

                return Task.FromResult((true, userName));
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Token validation failed");
                return Task.FromResult<(bool, string?)>((false, null));
            }
        }

        public async Task<LoginResponseDto?> GetCachedUserDtoAsync(string? userName)
        {
            if (string.IsNullOrEmpty(userName))
                return null;

            return await _cacheService.GetOrSetAsync(
                $"auth:userdto:{userName.ToUpperInvariant()}",
                async () =>
                {
                    var authToken = await _cacheService.GetAsync<string>($"auth:{userName.ToUpperInvariant()}").ConfigureAwait(false);
                    if (string.IsNullOrEmpty(authToken))
                        return null;

                    return new LoginResponseDto
                    {
                        AuthenticationToken = authToken,
                        UserName = userName,
                        UserId = 0,
                        FarsiName = string.Empty,
                        NeedPasswordChange = null
                    };
                },
                TimeSpan.FromMinutes(30)
            );
        }
    }
}
