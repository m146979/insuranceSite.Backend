using System.Text;

using InsuranceSite.BackEnd.Infrastructure.Logging;

using Microsoft.AspNetCore.Http;

using Serilog;
using Serilog.Core;
using Serilog.Events;

using Xunit;

namespace InsuranceSite.BackEnd.InfrastructureTest.Services.Logging
{
    [Collection("SerilogStaticState")]
    public sealed class LoggingHttpMessageHandlerRound2Tests : IDisposable
    {
        private readonly StubHttpMessageHandler _inner = new();
        private readonly RecordingSink _sink = new();
        private readonly HttpContextAccessor _accessor = new();

        public LoggingHttpMessageHandlerRound2Tests()
        {
            Log.Logger = new LoggerConfiguration()
                .MinimumLevel.Debug()
                .Enrich.FromLogContext()
                .WriteTo.Sink(_sink)
                .CreateLogger();
        }

        public void Dispose()
        {
            GC.SuppressFinalize(this);
            Log.Logger = new LoggerConfiguration().MinimumLevel.Fatal().CreateLogger();
        }

        private LoggingHttpMessageHandler CreateHandler(int maxBodyBytes = 64 * 1024) =>
            new(_accessor, maxBodyBytes) { InnerHandler = _inner };

        private static HttpRequestMessage JsonPost(string json) =>
            new(HttpMethod.Post, "https://unit.test/echo")
            {
                Content = new StringContent(json, Encoding.UTF8, "application/json")
            };

        private static HttpResponseMessage JsonResponse(string json) =>
            new(System.Net.HttpStatusCode.OK)
            {
                Content = new StringContent(json, Encoding.UTF8, "application/json")
            };

        private static HttpResponseMessage TextResponse(System.Net.HttpStatusCode status, string text, string mediaType = "text/plain") =>
            new(status) { Content = new StringContent(text, Encoding.UTF8, mediaType) };

        [Fact]
        public async Task SendAsync_NoHttpContext_UsesGeneratedRequestId()
        {
            var handler = CreateHandler();

            await new HttpClient(handler).SendAsync(JsonPost("{}"), CancellationToken.None);

            var request = _inner.LastRequest!;
            var requestId = request.Headers.GetValues("X-Request-ID").Single();
            Assert.False(string.IsNullOrWhiteSpace(requestId));
            Assert.Equal(32, requestId.Length); // Guid "N" format
        }

        [Fact]
        public async Task SendAsync_EmptyTraceIdentifier_FallsBackToGuid()
        {
            var ctx = new DefaultHttpContext();
            _accessor.HttpContext = ctx;

            var handler = CreateHandler();

            await new HttpClient(handler).SendAsync(JsonPost("{}"), CancellationToken.None);

            var requestId = _inner.LastRequest!.Headers.GetValues("X-Request-ID").Single();
            Assert.False(string.IsNullOrWhiteSpace(requestId));
        }

        [Fact]
        public async Task SendAsync_NoContent_SkipsRequestBodyCapture()
        {
            var handler = CreateHandler();

            await new HttpClient(handler).SendAsync(
                new HttpRequestMessage(HttpMethod.Get, "https://unit.test/"), CancellationToken.None);

            var captured = _sink.Captured("EXTERNAL-REQ");
            var note = captured!.Properties["ExternalRequestBodyNote"].LiteralValue() as string;
            Assert.Equal("Empty", note);
        }

        [Fact]
        public async Task SendAsync_UnknownContentLength_SkipsCapture()
        {
            var handler = CreateHandler();
            var bytes = Encoding.UTF8.GetBytes("{}");
            var nonSeekable = new MemoryStream(bytes);
            var content = new StreamContent(new WrappedStream(nonSeekable, canSeek: false));
            content.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("application/json");
            var request = new HttpRequestMessage(HttpMethod.Post, "https://unit.test/") { Content = content };

            await new HttpClient(handler).SendAsync(request, CancellationToken.None);

            var captured = _sink.Captured("EXTERNAL-REQ");
            var note = captured!.Properties["ExternalRequestBodyNote"].LiteralValue() as string;
            Assert.Equal("Skipped:UnknownLength", note);
        }

        private sealed class WrappedStream(Stream inner, bool canSeek) : Stream
        {
            public override bool CanRead => inner.CanRead;
            public override bool CanSeek => canSeek && inner.CanSeek;
            public override bool CanWrite => inner.CanWrite;
            public override long Length => inner.Length;
            public override long Position { get => inner.Position; set => inner.Position = value; }
            public override void Flush() => inner.Flush();
            public override int Read(byte[] buffer, int offset, int count) => inner.Read(buffer, offset, count);
            public override long Seek(long offset, System.IO.SeekOrigin origin) => inner.Seek(offset, origin);
            public override void SetLength(long value) => inner.SetLength(value);
            public override void Write(byte[] buffer, int offset, int count) => inner.Write(buffer, offset, count);
        }

        [Fact]
        public async Task SendAsync_TextualPlusJsonContentType_IsCaptured()
        {
            var handler = CreateHandler();

            await new HttpClient(handler).SendAsync(
                JsonPost("""{"vendor":"vnd+json"}"""), CancellationToken.None);

            var captured = _sink.Captured("EXTERNAL-REQ");
            Assert.NotNull(captured);
        }

        [Fact]
        public async Task SendAsync_JsonArrayBody_RedactsNestedSensitiveKeys()
        {
            var handler = CreateHandler();

            await new HttpClient(handler).SendAsync(
                JsonPost("""[{"name":"a","password":"secret1"},{"name":"b","api_key":"secret2"}]"""),
                CancellationToken.None);

            var captured = _sink.Captured("EXTERNAL-REQ");
            var body = captured!.Properties["ExternalRequestBody"].LiteralValue() as string;
            Assert.DoesNotContain("secret1", body);
            Assert.DoesNotContain("secret2", body);
        }

        [Fact]
        public async Task SendAsync_OversizedJsonBody_IsTruncatedInLog()
        {
            var handler = CreateHandler();
            var longValue = new string('x', 5000);

            await new HttpClient(handler).SendAsync(
                JsonPost($$"""{"value":"{{longValue}}"}"""), CancellationToken.None);

            var captured = _sink.Captured("EXTERNAL-REQ");
            var body = captured!.Properties["ExternalRequestBody"].LiteralValue() as string;
            Assert.Contains("truncated", body);
        }

        [Fact]
        public async Task SendAsync_JsonResponse_IsCapturedAndRedacted()
        {
            _inner.Response = JsonResponse("""{"token":"top-secret","ok":true}""");
            var handler = CreateHandler();

            await new HttpClient(handler).SendAsync(JsonPost("{}"), CancellationToken.None);

            var captured = _sink.Captured("EXTERNAL-RES");
            var body = captured!.Properties["ExternalResponseBody"].LiteralValue() as string;
            Assert.DoesNotContain("top-secret", body);
            Assert.Contains("[REDACTED]", body);
        }

        [Fact]
        public async Task SendAsync_NonTextualResponse_IsSkipped()
        {
            _inner.Response = TextResponse(System.Net.HttpStatusCode.OK, "bin", "application/octet-stream");
            var handler = CreateHandler();

            await new HttpClient(handler).SendAsync(JsonPost("{}"), CancellationToken.None);

            var captured = _sink.Captured("EXTERNAL-RES");
            var note = captured!.Properties["ExternalResponseBodyNote"].LiteralValue() as string;
            Assert.Equal("Skipped:NonTextContentType", note);
        }

        [Fact]
        public async Task SendAsync_EmptyResponse_IsNoted()
        {
            _inner.Response = TextResponse(System.Net.HttpStatusCode.OK, "");
            var handler = CreateHandler();

            await new HttpClient(handler).SendAsync(JsonPost("{}"), CancellationToken.None);

            var captured = _sink.Captured("EXTERNAL-RES");
            var note = captured!.Properties["ExternalResponseBodyNote"].LiteralValue() as string;
            Assert.Equal("Empty", note);
        }

        [Fact]
        public async Task SendAsync_OversizedResponse_IsSkipped()
        {
            _inner.Response = TextResponse(System.Net.HttpStatusCode.OK, new string('a', 100));
            var handler = CreateHandler(maxBodyBytes: 8);

            await new HttpClient(handler).SendAsync(JsonPost("{}"), CancellationToken.None);

            var captured = _sink.Captured("EXTERNAL-RES");
            var note = captured!.Properties["ExternalResponseBodyNote"].LiteralValue() as string;
            Assert.StartsWith("Skipped:TooLarge", note);
        }

        [Fact]
        public async Task SendAsync_SuccessResponse_LogsInformationWithoutWarning()
        {
            _inner.Response = JsonResponse("""{"ok":true}""");
            var handler = CreateHandler();

            await new HttpClient(handler).SendAsync(JsonPost("{}"), CancellationToken.None);

            Assert.NotNull(_sink.Captured("EXTERNAL-RES"));
            Assert.Null(_sink.LastWarning("Non-success status"));
        }

        private sealed class StubHttpMessageHandler : HttpMessageHandler
        {
            public HttpRequestMessage? LastRequest { get; private set; }
            public HttpResponseMessage Response { get; set; } = new(System.Net.HttpStatusCode.OK);
            public Exception? Throw { get; set; }

            protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
            {
                LastRequest = request;
                if (Throw != null)
                    return Task.FromException<HttpResponseMessage>(Throw);
                return Task.FromResult(Response);
            }
        }

        private sealed class RecordingSink : ILogEventSink
        {
            private readonly List<LogEvent> _events = [];
            private readonly object _lock = new();

            public void Emit(LogEvent logEvent)
            {
                lock (_lock)
                {
                    _events.Add(logEvent);
                }
            }

            public LogEvent? Captured(string messageTemplateContains) =>
                Snapshot().LastOrDefault(e => e.MessageTemplate.Text.Contains(messageTemplateContains, StringComparison.Ordinal));

            public LogEvent? LastWarning(string text) =>
                Snapshot().LastOrDefault(e => e.Level == LogEventLevel.Warning && e.RenderMessage().Contains(text, StringComparison.Ordinal));

            public LogEvent? LastError(string text) =>
                Snapshot().LastOrDefault(e => e.Level == LogEventLevel.Error && e.RenderMessage().Contains(text, StringComparison.Ordinal));

            private LogEvent[] Snapshot()
            {
                lock (_lock)
                {
                    return [.. _events];
                }
            }
        }
    }
}

namespace InsuranceSite.BackEnd.InfrastructureTest.Services.Logging
{
    [CollectionDefinition("SerilogStaticState")]
    public class SerilogStaticStateCollection
    {
    }
}