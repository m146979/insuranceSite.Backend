using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Token;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Handlers.Token;

using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

using Xunit;

namespace InsuranceSite.BackEnd.ApiTest.Handlers
{
    public class TokenValidationRequestHandlerTests
    {
        private const string JwtSecret = "0123456789abcdef0123456789abcdef";

        private static IConfiguration CreateConfiguration() =>
            new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["JwtSettings:Issuer"] = "test-issuer",
                ["JwtSettings:Audience"] = "test-audience",
                ["JwtSettings:Secret"] = JwtSecret
            }).Build();

        private static string MintToken(string userName, string issuer = "test-issuer", string audience = "test-audience")
        {
            var handler = new JwtSecurityTokenHandler();
            var descriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[] { new Claim(JwtRegisteredClaimNames.UniqueName, userName) }),
                Expires = DateTime.UtcNow.AddMinutes(30),
                Issuer = issuer,
                Audience = audience,
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(Encoding.UTF8.GetBytes(JwtSecret)),
                    SecurityAlgorithms.HmacSha256Signature)
            };
            return handler.WriteToken(handler.CreateToken(descriptor));
        }

        [Fact]
        public async Task Handle_ValidToken_ReturnsValidatedToken()
        {
            var sut = new TokenValidationRequestHandler(CreateConfiguration());
            var token = MintToken("user.a");

            var response = await sut.Handle(new TokenValidationRequest { Token = token }, CancellationToken.None);

            Assert.NotNull(response.Token);
        }

        [Fact]
        public async Task Handle_TamperedSignature_ThrowsUnauthorizedAccess()
        {
            var sut = new TokenValidationRequestHandler(CreateConfiguration());
            var token = MintToken("user.a", "wrong-issuer");

            await Assert.ThrowsAsync<UnauthorizedAccessException>(
                () => sut.Handle(new TokenValidationRequest { Token = token }, CancellationToken.None));
        }

        [Fact]
        public async Task Handle_ExpiredToken_ThrowsUnauthorizedAccess()
        {
            var sut = new TokenValidationRequestHandler(CreateConfiguration());
            var handler = new JwtSecurityTokenHandler();
            var descriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[] { new Claim(JwtRegisteredClaimNames.UniqueName, "user.a") }),
                NotBefore = DateTime.UtcNow.AddMinutes(-30),
                Expires = DateTime.UtcNow.AddMinutes(-10),
                Issuer = "test-issuer",
                Audience = "test-audience",
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(Encoding.UTF8.GetBytes(JwtSecret)),
                    SecurityAlgorithms.HmacSha256Signature)
            };
            var expired = handler.WriteToken(handler.CreateToken(descriptor));

            await Assert.ThrowsAsync<UnauthorizedAccessException>(
                () => sut.Handle(new TokenValidationRequest { Token = expired }, CancellationToken.None));
        }
    }
}
