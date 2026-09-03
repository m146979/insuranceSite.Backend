using InsuranceSite.BackEnd.Common.Utilities.Converters;

using Microsoft.Extensions.Configuration;

using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

using Microsoft.IdentityModel.Tokens;

using Xunit;

namespace InsuranceSite.BackEnd.CommonTest.Utilities
{
    public class EncryptionToolsRound2Test
    {
        private const string Key = "xfPkIXQsypos6PFshnVHlL+bSZrkEePQ1pigBvGMcfg=";
        private const string LegacyIv = "LU4NtyzPCTslFb0fLICzyg==";

        [Fact]
        public void EncryptDecrypt_RoundTrip_ReturnsOriginal()
        {
            var original = "سلام دنیا 123!@#";
            var encrypted = EncryptionTools.EncryptData(original);

            Assert.NotEqual(original, encrypted);
            Assert.Equal(original, EncryptionTools.DecryptData(encrypted));
        }

        [Fact]
        public void EncryptData_SameInput_DifferentCiphertexts()
        {
            var first = EncryptionTools.EncryptData("payload");
            var second = EncryptionTools.EncryptData("payload");

            Assert.NotEqual(first, second); // random IV per call
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        public void EncryptData_NullOrEmpty_Throws(string? value)
        {
            Assert.Throws<ArgumentNullException>(() => EncryptionTools.EncryptData(value!));
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        public void DecryptData_NullOrEmpty_Throws(string? value)
        {
            Assert.Throws<ArgumentNullException>(() => EncryptionTools.DecryptData(value!));
        }

        [Fact]
        public void DecryptData_MissingIv_ThrowsCryptographicException()
        {
            // 16 bytes == IV only, no ciphertext
            var hex = ConvertTools.ToHexString(new byte[16]);
            Assert.Throws<CryptographicException>(() => EncryptionTools.DecryptData(hex));
        }

        [Fact]
        public void DecryptData_CorruptedPayload_FallbackAlsoFails_AndThrows()
        {
            // 48 bytes of fixed pseudo-random data: the primary CBC decryption fails the
            // padding check, the legacy-IV fallback runs and fails too -> CryptographicException.
            var corrupted = Enumerable.Range(0, 48).Select(i => (byte)((i * 37 + 11) % 256)).ToArray();
            var hex = ConvertTools.ToHexString(corrupted);

            Assert.Throws<CryptographicException>(() => EncryptionTools.DecryptData(hex));
        }

        [Fact]
        public void JwtTools_ExtractJwtParams_ReturnsDecryptedClaimValues()
        {
            var configuration = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["JwtSettings:Secret"] = "0123456789abcdef0123456789abcdef",
                ["JwtSettings:Issuer"] = "test-issuer",
                ["JwtSettings:Audience"] = "test-audience"
            }).Build();

            var authToken = EncryptionTools.EncryptData("auth-plain");
            var appToken = EncryptionTools.EncryptData("app-plain");

            var handler = new JwtSecurityTokenHandler();
            var descriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[]
                {
                    new Claim("authToken", authToken),
                    new Claim("appToken", appToken),
                    new Claim("corpId", "7"),
                    new Claim("username", "user.a")
                }),
                Expires = DateTime.UtcNow.AddMinutes(15),
                Issuer = "test-issuer",
                Audience = "test-audience",
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(Encoding.ASCII.GetBytes("0123456789abcdef0123456789abcdef")),
                    SecurityAlgorithms.HmacSha256Signature)
            };
            var token = handler.WriteToken(handler.CreateToken(descriptor));

            JwtTools.ExtractJwtParams(configuration, token, out var extractedAuth, out var extractedApp, out var corpId, out var userName);

            Assert.Equal("auth-plain", extractedAuth);
            Assert.Equal("app-plain", extractedApp);
            Assert.Equal("7", corpId);
            Assert.Equal("user.a", userName);
        }

        [Fact]
        public void JwtTools_NullConfiguration_Throws()
        {
            Assert.Throws<ArgumentNullException>(
                () => JwtTools.ExtractJwtParams(null!, "token", out _, out _, out _, out _));
        }
    }
}
