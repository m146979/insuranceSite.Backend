using InsuranceSite.BackEnd.Common.Utilities.Web;

using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;

using Xunit;

namespace InsuranceSite.BackEnd.CommonTest.Utilities.Web
{
    public class JwtTokenExtractorRound2Test
    {
        private static JwtTokenExtractor CreateExtractor() =>
            new(new ConfigurationBuilder().Build());

        [Fact]
        public void TryExtractToken_NullContext_Throws()
        {
            Assert.Throws<ArgumentNullException>(() => CreateExtractor().TryExtractToken(null!, out _));
        }

        [Fact]
        public void TryExtractToken_NoAuthorizationHeader_ReturnsFalse()
        {
            var context = new DefaultHttpContext();

            Assert.False(CreateExtractor().TryExtractToken(context, out var token));
            Assert.Equal(string.Empty, token);
        }

        [Fact]
        public void TryExtractToken_EmptyAuthorizationHeader_ReturnsFalse()
        {
            var context = new DefaultHttpContext();
            context.Request.Headers.Append("Authorization", string.Empty);

            Assert.False(CreateExtractor().TryExtractToken(context, out _));
        }

        [Theory]
        [InlineData("Basic dXNlcjpwYXNz")]
        [InlineData("Token abc123")]
        public void TryExtractToken_NonBearerScheme_ReturnsFalse(string headerValue)
        {
            var context = new DefaultHttpContext();
            context.Request.Headers.Append("Authorization", headerValue);

            Assert.False(CreateExtractor().TryExtractToken(context, out var token));
            Assert.Equal(string.Empty, token);
        }

        [Theory]
        [InlineData("Bearer abc.def.ghi", "abc.def.ghi")]
        [InlineData("bearer abc.def.ghi", "abc.def.ghi")]
        [InlineData("BEARER abc.def.ghi", "abc.def.ghi")]
        [InlineData("Bearer   spaced-token  ", "spaced-token")]
        public void TryExtractToken_BearerScheme_ExtractsToken(string headerValue, string expected)
        {
            var context = new DefaultHttpContext();
            context.Request.Headers.Append("Authorization", headerValue);

            Assert.True(CreateExtractor().TryExtractToken(context, out var token));
            Assert.Equal(expected, token);
        }

        [Fact]
        public void TryExtractToken_BearerWithoutToken_ReturnsFalse()
        {
            var context = new DefaultHttpContext();
            context.Request.Headers.Append("Authorization", "Bearer ");

            Assert.False(CreateExtractor().TryExtractToken(context, out var token));
            Assert.Equal(string.Empty, token);
        }
    }
}
