using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Token;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.Token;
using InsuranceSite.BackEnd.Common.Messages;
using MediatR;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Text;

namespace InsuranceSite.BackEnd.Application.NoneAggregateContributors.Handlers.Token
{
    public class TokenValidationRequestHandler : IRequestHandler<TokenValidationRequest, TokenValidationResponse>
    {
        private readonly IConfiguration _configuration;

        public TokenValidationRequestHandler(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public Task<TokenValidationResponse> Handle(TokenValidationRequest request, CancellationToken cancellationToken)
        {
            var jwtSettings = _configuration.GetSection("JwtSettings");
            var secret = jwtSettings["Secret"];
            var issuer = jwtSettings["Issuer"];
            var audience = jwtSettings["Audience"];
            var tokenHandler = new JwtSecurityTokenHandler();
            ArgumentNullException.ThrowIfNull(request);
            try
            {
                var validationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidIssuer = issuer,
                    ValidateAudience = true,
                    ValidAudience = audience,
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(
                        Encoding.UTF8.GetBytes(secret!)),
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.FromMinutes(1)
                };

                tokenHandler.ValidateToken(request.Token, validationParameters, out SecurityToken validatedToken);
                return Task.FromResult(new TokenValidationResponse { Token = validatedToken });
            }
            catch (Exception)
            {
                throw new UnauthorizedAccessException(CommonMessages.JwtTokenWasntValid);
            }
        }
    }
}
