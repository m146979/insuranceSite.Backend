using System.Text;

using InsuranceSite.BackEnd.Common.Utilities.Web;

using Microsoft.AspNetCore.Http;

using Xunit;

namespace InsuranceSite.BackEnd.CommonTest.Utilities.Web
{
    public class ApiRequestBodyReaderTests
    {
        private readonly ApiRequestBodyReader _sut = new();

        [Theory]
        [InlineData(null, false)]
        [InlineData("", false)]
        [InlineData("/api/v1/authentication/login", false)]
        [InlineData("/api/v1/user/password", false)]
        [InlineData("/api/v1/user/create", true)]
        [InlineData("/api/v1/Authentication/Login", false)]
        [InlineData("/api/v1/products", true)]
        public void ShouldCaptureBody_SensitiveRoutesAreExcluded(string? path, bool expected)
        {
            Assert.Equal(expected, _sut.ShouldCaptureBody(path!));
        }

        [Fact]
        public async Task ReadBodyAsync_EmptyBody_ReturnsEmptyString()
        {
            var context = new DefaultHttpContext();
            context.Request.ContentLength = 0;

            var body = await _sut.ReadBodyAsync(context);

            Assert.Equal(string.Empty, body);
        }

        [Fact]
        public async Task ReadBodyAsync_NoContentLength_ReturnsEmptyString()
        {
            var context = new DefaultHttpContext();

            var body = await _sut.ReadBodyAsync(context);

            Assert.Equal(string.Empty, body);
        }

        [Fact]
        public async Task ReadBodyAsync_WithBody_ReturnsContentAndResetsPosition()
        {
            var context = new DefaultHttpContext();
            var payload = """{"value":42}""";
            var bytes = Encoding.UTF8.GetBytes(payload);
            context.Request.Body = new MemoryStream(bytes);
            context.Request.ContentLength = bytes.Length;

            var body = await _sut.ReadBodyAsync(context);

            Assert.Equal(payload, body);
            // Body must remain readable (buffering enabled, position reset).
            using var verify = new StreamReader(context.Request.Body, Encoding.UTF8, false, 2048, leaveOpen: true);
            Assert.Equal(payload, await verify.ReadToEndAsync());
        }

        [Fact]
        public async Task ReadBodyAsync_UnseekableThrowingBody_ReturnsErrorPlaceholder()
        {
            var context = new DefaultHttpContext();
            var throwingStream = new ThrowingStream();
            context.Request.Body = throwingStream;
            context.Request.ContentLength = 10;

            var body = await _sut.ReadBodyAsync(context);

            Assert.Equal("[Error reading request body]", body);
        }

        [Fact]
        public async Task ReadBodyAsync_NullContext_Throws()
        {
            await Assert.ThrowsAsync<ArgumentNullException>(() => _sut.ReadBodyAsync(null!));
        }

        private sealed class ThrowingStream : Stream
        {
            public override bool CanRead => true;
            public override bool CanSeek => true;
            public override bool CanWrite => true;
            public override long Length => 10;
            public override long Position { get; set; }
            public override void Flush() { }
            public override int Read(byte[] buffer, int offset, int count) => throw new IOException("boom");
            public override long Seek(long offset, SeekOrigin origin) => 0;
            public override void SetLength(long value) { }
            public override void Write(byte[] buffer, int offset, int count) { }
        }
    }
}
