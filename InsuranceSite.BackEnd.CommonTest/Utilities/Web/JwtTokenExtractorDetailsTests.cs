using InsuranceSite.BackEnd.Common.Utilities.Web;

using Microsoft.Extensions.Configuration;

using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

using Microsoft.IdentityModel.Tokens;

using Xunit;

namespace InsuranceSite.BackEnd.CommonTest.Utilities.Web
{
    public class JwtTokenExtractorDetailsTests
    {
        private const string Secret = "0123456789abcdef0123456789abcdef";

        private static IConfiguration CreateConfiguration() =>
            new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["JwtSettings:Secret"] = Secret,
                ["JwtSettings:Issuer"] = "test-issuer",
                ["JwtSettings:Audience"] = "test-audience"
            }).Build();

        private static string MintToken()
        {
            var handler = new JwtSecurityTokenHandler();
            var descriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[]
                {
                    new Claim("authToken", InsuranceSite.BackEnd.Common.Utilities.Converters.EncryptionTools.EncryptData("auth-plain")),
                    new Claim("appToken", InsuranceSite.BackEnd.Common.Utilities.Converters.EncryptionTools.EncryptData("app-plain")),
                    new Claim("corpId", "9"),
                    new Claim("username", "user.a")
                }),
                Expires = DateTime.UtcNow.AddMinutes(15),
                Issuer = "test-issuer",
                Audience = "test-audience",
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(Encoding.ASCII.GetBytes(Secret)),
                    SecurityAlgorithms.HmacSha256Signature)
            };
            return handler.WriteToken(handler.CreateToken(descriptor));
        }

        [Fact]
        public void ExtractTokenDetails_ValidToken_ReturnsDecryptedDetails()
        {
            var extractor = new JwtTokenExtractor(CreateConfiguration());

            extractor.ExtractTokenDetails(MintToken(), out var authToken, out var appToken, out var corpId, out var userName);

            Assert.Equal("auth-plain", authToken);
            Assert.Equal("app-plain", appToken);
            Assert.Equal("9", corpId);
            Assert.Equal("user.a", userName);
        }
    }
}
