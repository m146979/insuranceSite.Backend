using Xunit;

using InsuranceSite.BackEnd.Common.Utilities.Web;

using Microsoft.AspNetCore.Http;

using Microsoft.Extensions.Configuration;

namespace InsuranceSite.BackEnd.CommonTest.Utilities.Web
{
    public class JwtTokenExtractorTest
    {
        private static DefaultHttpContext CreateContextWithAuth(string? header)
        {
            var ctx = new DefaultHttpContext();
            if (header != null)
                ctx.Request.Headers.Authorization = header;
            return ctx;
        }

        [Fact]
        public void TryExtractToken_ValidBearer_ReturnsToken()
        {
            var extractor = new JwtTokenExtractor(new ConfigurationBuilder().Build());
            var ctx = CreateContextWithAuth("Bearer abc123");
            var ok = extractor.TryExtractToken(ctx, out var token);
            Assert.True(ok);
            Assert.Equal("abc123", token);
        }

        [Fact]
        public void TryExtractToken_NoHeader_ReturnsFalse()
        {
            var extractor = new JwtTokenExtractor(new ConfigurationBuilder().Build());
            var ctx = CreateContextWithAuth(null);
            Assert.False(extractor.TryExtractToken(ctx, out _));
        }

        [Fact]
        public void TryExtractToken_NonBearerHeader_ReturnsFalse()
        {
            var extractor = new JwtTokenExtractor(new ConfigurationBuilder().Build());
            var ctx = CreateContextWithAuth("Basic abc123");
            Assert.False(extractor.TryExtractToken(ctx, out _));
        }

        [Fact]
        public void TryExtractToken_EmptyBearer_ReturnsFalse()
        {
            var extractor = new JwtTokenExtractor(new ConfigurationBuilder().Build());
            var ctx = CreateContextWithAuth("Bearer ");
            Assert.False(extractor.TryExtractToken(ctx, out _));
        }

        [Fact]
        public void TryExtractToken_NullContext_Throws()
        {
            var extractor = new JwtTokenExtractor(new ConfigurationBuilder().Build());
            Assert.Throws<System.ArgumentNullException>(() => extractor.TryExtractToken(null!, out _));
        }

        [Fact]
        public void ExtractTokenDetails_InvalidToken_Throws()
        {
            var config = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["JwtSettings:Secret"] = "xfPkIXQsypos6PFshnVHlL+bSZrkEePQ1pigBvGMcfg=",
                    ["JwtSettings:Issuer"] = "issuer",
                    ["JwtSettings:Audience"] = "audience",
                })
                .Build();
            var extractor = new JwtTokenExtractor(config);
            Assert.ThrowsAny<System.Exception>(() =>
                extractor.ExtractTokenDetails("not-a-jwt", out _, out _, out _, out _));
        }
    }
}
