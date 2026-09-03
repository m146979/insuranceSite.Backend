using InsuranceSite.BackEnd.Application.Services.Authentication;
using InsuranceSite.BackEnd.Application.Services.Authentication.Interfaces;

using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

using Moq;

using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

using Xunit;

namespace InsuranceSite.BackEnd.ApiTest.Services
{
    public class RequestHeaderContextTests
    {
        private const string JwtSecret = "0123456789abcdef0123456789abcdef";

        private static IConfiguration CreateJwtConfiguration() =>
            new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["JwtSettings:Issuer"] = "test-issuer",
                ["JwtSettings:Audience"] = "test-audience",
                ["JwtSettings:Secret"] = JwtSecret
            }).Build();

        private static string MintToken(string userName)
        {
            var handler = new JwtSecurityTokenHandler();
            var descriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[]
                {
                    new Claim(JwtRegisteredClaimNames.UniqueName, userName),
                    new Claim(JwtRegisteredClaimNames.Sub, "42")
                }),
                Expires = DateTime.UtcNow.AddMinutes(30),
                Issuer = "test-issuer",
                Audience = "test-audience",
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(Encoding.UTF8.GetBytes(JwtSecret)),
                    SecurityAlgorithms.HmacSha256Signature)
            };
            return handler.WriteToken(handler.CreateToken(descriptor));
        }

        [Fact]
        public async Task EmptyContext_ReturnsNulls()
        {
            var sut = new RequestHeaderContext();

            Assert.Null(sut.GetAuthenticationToken());
            Assert.Null(sut.GetAppToken());
            Assert.Null(sut.GetCorpId());
            Assert.Null(await sut.GetContractId());
            Assert.Equal(string.Empty, sut.GetHeaderValueOrDefault("anything"));
            Assert.Empty(sut.Headers);
        }

        [Fact]
        public void Setters_AddAndUpdateHeaders()
        {
            var sut = new RequestHeaderContext();
            sut.SetAuthenticationToken("auth-1");
            sut.SetAppToken("app-1");
            sut.SetCorpId("7");

            Assert.Equal("auth-1", sut.GetAuthenticationToken());
            Assert.Equal("app-1", sut.GetAppToken());
            Assert.Equal("7", sut.GetCorpId());

            sut.SetAuthenticationToken("auth-2");
            Assert.Equal("auth-2", sut.GetAuthenticationToken());
        }

        [Fact]
        public void AddOrUpdateHeader_IgnoresInvalidInput()
        {
            var sut = new RequestHeaderContext();
            sut.AddOrUpdateHeader("", "value");
            sut.AddOrUpdateHeader(null!, "value");
            sut.AddOrUpdateHeader("key", null!);

            Assert.Empty(sut.Headers);
        }

        [Fact]
        public void GetHeaderValueOrDefault_ReturnsDefaultValueWhenMissing()
        {
            var sut = new RequestHeaderContext();
            Assert.Equal("fallback", sut.GetHeaderValueOrDefault("missing", "fallback"));
        }

        [Fact]
        public void SetHeaders_NullResetsToEmpty()
        {
            var sut = new RequestHeaderContext();
            sut.SetAuthenticationToken("auth-1");

            sut.SetHeaders(null!);

            Assert.Empty(sut.Headers);
        }

        [Fact]
        public void SetHeaders_ReplacesDictionary()
        {
            var sut = new RequestHeaderContext();
            sut.SetHeaders(new Dictionary<string, string> { ["corpId"] = "9" });

            Assert.Equal("9", sut.GetCorpId());
        }

        [Fact]
        public async Task GetContractId_FromHeaders()
        {
            var sut = new RequestHeaderContext();
            sut.AddOrUpdateHeader("contractId", "c-1");

            Assert.Equal("c-1", await sut.GetContractId());
        }

        [Fact]
        public async Task GetContractId_CachedValueTakesPrecedence()
        {
            var sut = new RequestHeaderContext { CachedContractId = "cached" };
            sut.AddOrUpdateHeader("contractId", "from-header");

            Assert.Equal("cached", await sut.GetContractId());
        }

        [Fact]
        public void GetAuthenticationToken_FallsBackToServiceJobTokenProvider()
        {
            var serviceJob = new Mock<IServiceJobTokenProvider>();
            serviceJob.Setup(p => p.GetToken()).Returns("sj-token");
            var sut = new RequestHeaderContext(
                CreateJwtConfiguration(), serviceJob.Object, Mock.Of<IAppTokenProvider>());

            Assert.Equal("sj-token", sut.GetAuthenticationToken());
        }

        [Fact]
        public void GetAppToken_FallsBackToAppTokenProvider()
        {
            var appToken = new Mock<IAppTokenProvider>();
            appToken.Setup(p => p.GetToken()).Returns("app-token");
            var sut = new RequestHeaderContext(
                CreateJwtConfiguration(), Mock.Of<IServiceJobTokenProvider>(), appToken.Object);

            Assert.Equal("app-token", sut.GetAppToken());
        }

        [Fact]
        public void HeaderValues_TakePrecedenceOverProviders()
        {
            var serviceJob = new Mock<IServiceJobTokenProvider>();
            serviceJob.Setup(p => p.GetToken()).Returns("sj-token");
            var sut = new RequestHeaderContext(
                CreateJwtConfiguration(), serviceJob.Object, Mock.Of<IAppTokenProvider>());
            sut.SetAuthenticationToken("header-token");

            Assert.Equal("header-token", sut.GetAuthenticationToken());
        }

        [Fact]
        public void AddUserToContext_ValidToken_PopulatesHeaders()
        {
            var config = CreateJwtConfiguration();
            var context = new RequestHeaderContext();
            var httpContext = new DefaultHttpContext();
            using var cache = new MemoryCache(new MemoryCacheOptions());
            cache.Set("auth:user.a", "auth-token");
            cache.Set("app:user.a", "app-token");

            // Keep the "unique_name" claim un-mapped so AddUserToContext can find it,
            // mirroring the production claim shape; restore the original mapping afterwards.
            var hadOriginal = JwtSecurityTokenHandler.DefaultInboundClaimTypeMap
                .TryGetValue(JwtRegisteredClaimNames.UniqueName, out var originalMapping);
            JwtSecurityTokenHandler.DefaultInboundClaimTypeMap[JwtRegisteredClaimNames.UniqueName] = JwtRegisteredClaimNames.UniqueName;
            try
            {
                context.AddUserToContext(config, httpContext, MintToken("user.a"), cache);
            }
            finally
            {
                if (hadOriginal)
                    JwtSecurityTokenHandler.DefaultInboundClaimTypeMap[JwtRegisteredClaimNames.UniqueName] = originalMapping!;
                else
                    JwtSecurityTokenHandler.DefaultInboundClaimTypeMap.Remove(JwtRegisteredClaimNames.UniqueName);
            }

            Assert.Equal("auth-token", context.GetAuthenticationToken());
            Assert.Equal("app-token", context.GetAppToken());
            Assert.Equal("user.a", context.GetHeaderValueOrDefault("username"));
            Assert.Equal("auth-token", httpContext.Request.Headers["authenticationToken"].ToString());
            Assert.Equal("app-token", httpContext.Request.Headers["appToken"].ToString());
        }

        [Fact]
        public void AddUserToContext_EmptyToken_ReturnsWithoutChanges()
        {
            var config = CreateJwtConfiguration();
            var context = new RequestHeaderContext();
            var httpContext = new DefaultHttpContext();
            using var cache = new MemoryCache(new MemoryCacheOptions());

            context.AddUserToContext(config, httpContext, "", cache);
            context.AddUserToContext(config, httpContext, null!, cache);

            Assert.Empty(context.Headers);
        }

        [Fact]
        public void AddUserToContext_InvalidToken_Throws()
        {
            var config = CreateJwtConfiguration();
            var context = new RequestHeaderContext();
            var httpContext = new DefaultHttpContext();
            using var cache = new MemoryCache(new MemoryCacheOptions());

            Assert.ThrowsAny<Exception>(() =>
                context.AddUserToContext(config, httpContext, "garbage-token", cache));
        }

        [Fact]
        public void AddUserToContext_NullConfiguration_Throws()
        {
            var context = new RequestHeaderContext();
            Assert.Throws<ArgumentNullException>(() =>
                context.AddUserToContext(null!, new DefaultHttpContext(), "token", new MemoryCache(new MemoryCacheOptions())));
        }
    }
}
