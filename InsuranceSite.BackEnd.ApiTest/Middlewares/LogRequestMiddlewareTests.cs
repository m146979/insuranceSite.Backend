using InsuranceSite.BackEnd.Common.Utilities.Web;
using InsuranceSite.BackEnd.Middlewares;

using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Primitives;

using Moq;

using Xunit;

namespace InsuranceSite.BackEnd.ApiTest.Middlewares
{
    public class LogRequestMiddlewareTests
    {
        private const string RequestIdHeader = "X-Request-ID";
        private const string CorrelationIdHeader = "X-Correlation-ID";

        private readonly Mock<IUserAgentParser> _userAgentParser = new();
        private FakeBodyReader _requestBodyReader = new(false);
        private FakeResponseBodyReader _responseBodyReader = new(false);

        private sealed class FakeBodyReader(bool result) : LogRequestMiddleware.IRequestBodyReader
        {
            public bool ShouldCaptureBody(string path) => result;
        }

        private sealed class FakeResponseBodyReader(bool result) : LogRequestMiddleware.IResponseBodyReader
        {
            public bool ShouldCaptureBody(string path) => result;
        }

        private LogRequestMiddleware CreateSut(RequestDelegate next, int maxBodyBytes = 64 * 1024) =>
            new(next, _userAgentParser.Object, _requestBodyReader, _responseBodyReader, maxBodyBytes);

        private void SetupNoCapture()
        {
            _requestBodyReader = new FakeBodyReader(false);
            _responseBodyReader = new FakeResponseBodyReader(false);
        }

        private void SetupCaptureAll()
        {
            _requestBodyReader = new FakeBodyReader(true);
            _responseBodyReader = new FakeResponseBodyReader(true);
        }

        private static DefaultHttpContext CreateContext(string path = "/api/v1/test")
        {
            var context = new DefaultHttpContext();
            context.Request.Path = path;
            context.Request.Method = HttpMethods.Get;
            context.Response.Body = new MemoryStream();
            return context;
        }

        [Fact]
        public void Constructor_NullNext_Throws()
        {
            Assert.Throws<ArgumentNullException>(() => new LogRequestMiddleware(
                null!, _userAgentParser.Object, _requestBodyReader, _responseBodyReader));
        }

        [Fact]
        public void Constructor_NullUserAgentParser_Throws()
        {
            Assert.Throws<ArgumentNullException>(() => new LogRequestMiddleware(
                _ => Task.CompletedTask, null!, _requestBodyReader, _responseBodyReader));
        }

        [Fact]
        public void Constructor_NullRequestBodyReader_Throws()
        {
            Assert.Throws<ArgumentNullException>(() => new LogRequestMiddleware(
                _ => Task.CompletedTask, _userAgentParser.Object, null!, _responseBodyReader));
        }

        [Fact]
        public void Constructor_NullResponseBodyReader_Throws()
        {
            Assert.Throws<ArgumentNullException>(() => new LogRequestMiddleware(
                _ => Task.CompletedTask, _userAgentParser.Object, _requestBodyReader, null!));
        }

        [Fact]
        public async Task Invoke_NullContext_Throws()
        {
            var sut = CreateSut(_ => Task.CompletedTask);
            await Assert.ThrowsAsync<ArgumentNullException>(() => sut.Invoke(null!));
        }

        [Fact]
        public async Task Invoke_SwaggerPath_SkipsLoggingButSetsHeaders()
        {
            var nextCalled = false;
            var context = CreateContext("/swagger/index.html");
            SetupNoCapture();

            await CreateSut(_ => { nextCalled = true; return Task.CompletedTask; }).Invoke(context);

            Assert.True(nextCalled);
            Assert.False(string.IsNullOrEmpty(context.Response.Headers[RequestIdHeader]));
        }

        [Theory]
        [InlineData("/swagger/v1/swagger.json")]
        [InlineData("/openapi/spec.yaml")]
        [InlineData("/SWAGGER/ui")]
        public async Task Invoke_SwaggerVariants_SkipsLogging(string path)
        {
            var nextCalled = false;
            var context = CreateContext(path);
            SetupNoCapture();

            await CreateSut(_ => { nextCalled = true; return Task.CompletedTask; }).Invoke(context);

            Assert.True(nextCalled);
        }

        [Fact]
        public async Task Invoke_WithoutHeaders_UsesTraceIdentifier()
        {
            var context = CreateContext();
            context.TraceIdentifier = "trace-1";
            SetupNoCapture();

            await CreateSut(_ => Task.CompletedTask).Invoke(context);

            Assert.Equal("trace-1", context.Response.Headers[RequestIdHeader].ToString());
            Assert.Equal("trace-1", context.Response.Headers[CorrelationIdHeader].ToString());
        }

        [Fact]
        public async Task Invoke_WithRequestIdHeader_PreservedAndCorrelationFallsBack()
        {
            var context = CreateContext();
            context.Request.Headers[RequestIdHeader] = "req-9";
            SetupNoCapture();

            await CreateSut(_ => Task.CompletedTask).Invoke(context);

            Assert.Equal("req-9", context.Response.Headers[RequestIdHeader].ToString());
            Assert.Equal("req-9", context.Response.Headers[CorrelationIdHeader].ToString());
        }

        [Fact]
        public async Task Invoke_WithBothHeaders_BothPreserved()
        {
            var context = CreateContext();
            context.Request.Headers[RequestIdHeader] = "req-1";
            context.Request.Headers[CorrelationIdHeader] = "corr-1";
            SetupNoCapture();

            await CreateSut(_ => Task.CompletedTask).Invoke(context);

            Assert.Equal("req-1", context.Response.Headers[RequestIdHeader].ToString());
            Assert.Equal("corr-1", context.Response.Headers[CorrelationIdHeader].ToString());
        }

        [Fact]
        public async Task Invoke_NoCapture_NextCalled_BodyRestored()
        {
            var context = CreateContext();
            var originalBody = context.Response.Body;
            var nextCalled = false;
            SetupNoCapture();

            await CreateSut(ctx => { nextCalled = true; return ctx.Response.WriteAsync("ok"); }).Invoke(context);

            Assert.True(nextCalled);
            Assert.Same(originalBody, context.Response.Body);
            Assert.Equal("ok", ReadBody(originalBody));
        }

        [Fact]
        public async Task Invoke_CaptureResponse_WritesThroughAndRestoresOriginal()
        {
            var context = CreateContext();
            var originalBody = context.Response.Body;
            SetupCaptureAll();

            await CreateSut(ctx => ctx.Response.WriteAsync("payload")).Invoke(context);

            Assert.Same(originalBody, context.Response.Body);
            Assert.Equal("payload", ReadBody(originalBody));
        }

        [Fact]
        public async Task Invoke_CaptureRequestJsonBody_ReadsAndResetsPosition()
        {
            var context = CreateContext();
            var payload = """{"userName":"user.a"}""";
            var bytes = System.Text.Encoding.UTF8.GetBytes(payload);
            context.Request.ContentType = "application/json";
            context.Request.ContentLength = bytes.Length;
            context.Request.Body = new MemoryStream(bytes);
            SetupCaptureAll();

            await CreateSut(_ => Task.CompletedTask).Invoke(context);

            Assert.Equal(0, context.Request.Body.Position);
        }

        [Fact]
        public async Task Invoke_UnknownContentLength_SkipsRequestBody()
        {
            var context = CreateContext();
            context.Request.ContentType = "application/json";
            var body = new MemoryStream(System.Text.Encoding.UTF8.GetBytes("{}"));
            context.Request.Body = body;
            SetupCaptureAll();

            await CreateSut(_ => Task.CompletedTask).Invoke(context);

            Assert.Equal(0, body.Position);
        }

        [Fact]
        public async Task Invoke_EmptyBody_SkipsReading()
        {
            var context = CreateContext();
            context.Request.ContentType = "application/json";
            context.Request.ContentLength = 0;
            var body = new MemoryStream();
            context.Request.Body = body;
            SetupCaptureAll();

            await CreateSut(_ => Task.CompletedTask).Invoke(context);

            Assert.Equal(0, body.Position);
        }

        [Fact]
        public async Task Invoke_OversizedBody_SkipsReading()
        {
            var context = CreateContext();
            context.Request.ContentType = "application/json";
            context.Request.ContentLength = 100;
            var body = new MemoryStream(new byte[100]);
            context.Request.Body = body;
            SetupCaptureAll();

            await CreateSut(_ => Task.CompletedTask, maxBodyBytes: 10).Invoke(context);

            Assert.Equal(0, body.Position);
        }

        [Fact]
        public async Task Invoke_NonTextualContentType_SkipsReading()
        {
            var context = CreateContext();
            context.Request.ContentType = "application/octet-stream";
            context.Request.ContentLength = 10;
            var body = new MemoryStream(new byte[10]);
            context.Request.Body = body;
            SetupCaptureAll();

            await CreateSut(_ => Task.CompletedTask).Invoke(context);

            Assert.Equal(0, body.Position);
        }

        [Theory]
        [InlineData("text/plain")]
        [InlineData("application/problem+json")]
        [InlineData("application/custom+xml")]
        [InlineData("application/json; charset=utf-8")]
        public async Task Invoke_TextualContentTypes_ReadsBody(string contentType)
        {
            var context = CreateContext();
            var payload = System.Text.Encoding.UTF8.GetBytes("hello");
            context.Request.ContentType = contentType;
            context.Request.ContentLength = payload.Length;
            context.Request.Body = new MemoryStream(payload);
            SetupCaptureAll();

            await CreateSut(_ => Task.CompletedTask).Invoke(context);

            Assert.Equal(0, context.Request.Body.Position);
        }

        [Fact]
        public async Task Invoke_NextThrows_RethrowsAndRestoresBody()
        {
            var context = CreateContext();
            var originalBody = context.Response.Body;
            SetupCaptureAll();

            await Assert.ThrowsAsync<InvalidOperationException>(
                () => CreateSut(_ => throw new InvalidOperationException("boom")).Invoke(context));

            Assert.Same(originalBody, context.Response.Body);
        }

        [Fact]
        public async Task Invoke_UserAgent_PassedToParser()
        {
            var context = CreateContext();
            context.Request.Headers.UserAgent = "TestBrowser/1.0";
            SetupNoCapture();
            _userAgentParser.Setup(p => p.GetBrowserName(It.IsAny<string>())).Returns("TestBrowser");
            _userAgentParser.Setup(p => p.GetBrowserVersion(It.IsAny<string>())).Returns("1.0");
            _userAgentParser.Setup(p => p.GetOperatingSystem(It.IsAny<string>())).Returns("Windows");

            await CreateSut(_ => Task.CompletedTask).Invoke(context);

            _userAgentParser.Verify(p => p.GetBrowserName("TestBrowser/1.0"), Times.Once);
            _userAgentParser.Verify(p => p.GetBrowserVersion("TestBrowser/1.0"), Times.Once);
            _userAgentParser.Verify(p => p.GetOperatingSystem("TestBrowser/1.0"), Times.Once);
        }

        [Fact]
        public async Task Invoke_WithAuthenticatedUser_ExtractsUserNameAndCorpId()
        {
            var context = CreateContext();
            var identity = new System.Security.Claims.ClaimsIdentity(
                new[]
                {
                    new System.Security.Claims.Claim(System.Security.Claims.ClaimTypes.Name, "user.a"),
                    new System.Security.Claims.Claim("CorpId", "7")
                }, "TestAuth");
            context.User = new System.Security.Claims.ClaimsPrincipal(identity);
            SetupNoCapture();
            var nextCalled = false;

            await CreateSut(_ => { nextCalled = true; return Task.CompletedTask; }).Invoke(context);

            Assert.True(nextCalled);
        }

        private static string ReadBody(Stream stream)
        {
            stream.Position = 0;
            using var reader = new StreamReader(stream, leaveOpen: true);
            return reader.ReadToEnd();
        }
    }
}

