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
    public class LoggingHttpMessageHandlerTests
    {
        private readonly StubHttpMessageHandler _inner = new();
        private readonly RecordingSink _sink = new();
        private readonly HttpContextAccessor _accessor = new();

        public LoggingHttpMessageHandlerTests()
        {
            Log.Logger = new LoggerConfiguration()
                .MinimumLevel.Debug()
                .Enrich.FromLogContext()
                .WriteTo.Sink(_sink)
                .CreateLogger();
        }

        private LoggingHttpMessageHandler CreateHandler(int maxBodyBytes = 64 * 1024)
        {
            var handler = new LoggingHttpMessageHandler(_accessor, maxBodyBytes)
            {
                InnerHandler = _inner
            };
            return handler;
        }

        private static HttpClient CreateClient(LoggingHttpMessageHandler handler) => new(handler);

        private static HttpRequestMessage CreateRequest(string json = """{"user":"u","password":"p"}""") =>
            new(HttpMethod.Post, "https://unit.test/echo")
            {
                Content = new StringContent(json, Encoding.UTF8, "application/json")
            };

        [Fact]
        public async Task SendAsync_AddsRequestIdAndCorrelationId()
        {
            var handler = CreateHandler();

            await CreateClient(handler).SendAsync(CreateRequest(), CancellationToken.None);

            Assert.True(_inner.LastRequest!.Headers.Contains("X-Request-ID"));
            Assert.True(_inner.LastRequest.Headers.Contains("X-Correlation-ID"));
        }

        [Fact]
        public async Task SendAsync_PropagatesIncomingRequestIds()
        {
            var ctx = new DefaultHttpContext();
            ctx.Request.Headers["X-Request-ID"] = "req-1";
            ctx.Request.Headers["X-Correlation-ID"] = "corr-1";
            _accessor.HttpContext = ctx;

            var handler = CreateHandler();

            await CreateClient(handler).SendAsync(CreateRequest(), CancellationToken.None);

            Assert.Equal("req-1", _inner.LastRequest!.Headers.GetValues("X-Request-ID").Single());
            Assert.Equal("corr-1", _inner.LastRequest.Headers.GetValues("X-Correlation-ID").Single());
        }

        [Fact]
        public async Task SendAsync_RedactsSensitiveHeadersInLog()
        {
            var handler = CreateHandler();
            var request = CreateRequest();
            request.Headers.Add("Authorization", "Bearer top-secret");

            await CreateClient(handler).SendAsync(request, CancellationToken.None);

            var captured = _sink.Captured("EXTERNAL-REQ");
            Assert.NotNull(captured);
            var rendered = captured!.Properties["ExternalRequestHeaders"]?.ToString() ?? string.Empty;
            Assert.Contains("[REDACTED]", rendered);
            Assert.DoesNotContain("top-secret", rendered);
        }

        [Fact]
        public async Task SendAsync_CapturesAndRedactsJsonBody()
        {
            var handler = CreateHandler();

            await CreateClient(handler).SendAsync(CreateRequest("""{"user":"u","password":"hunter2"}"""), CancellationToken.None);

            var captured = _sink.Captured("EXTERNAL-REQ");
            Assert.NotNull(captured);
            var body = captured!.Properties["ExternalRequestBody"].LiteralValue() as string;
            Assert.DoesNotContain("hunter2", body);
            Assert.Contains("[REDACTED]", body);
        }

        [Fact]
        public async Task SendAsync_NonTextualBody_IsSkipped()
        {
            var handler = CreateHandler();
            var request = new HttpRequestMessage(HttpMethod.Post, "https://unit.test/bin")
            {
                Content = new ByteArrayContent([0x01, 0x02, 0x03])
            };
            request.Content.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("application/octet-stream");

            await CreateClient(handler).SendAsync(request, CancellationToken.None);

            var captured = _sink.Captured("EXTERNAL-REQ");
            var note = captured!.Properties["ExternalRequestBodyNote"].LiteralValue() as string;
            Assert.Equal("Skipped:NonTextContentType", note);
        }

        [Fact]
        public async Task SendAsync_OversizedBody_IsSkipped()
        {
            var handler = CreateHandler(maxBodyBytes: 8);
            var request = CreateRequest("""{"pad":"xxxxxxxxxxxxxxxxxxxx"}""");

            await CreateClient(handler).SendAsync(request, CancellationToken.None);

            var captured = _sink.Captured("EXTERNAL-REQ");
            var note = captured!.Properties["ExternalRequestBodyNote"].LiteralValue() as string;
            Assert.StartsWith("Skipped:TooLarge", note);
        }

        [Fact]
        public async Task SendAsync_LogsWarningOnNonSuccessStatus()
        {
            _inner.Response = new HttpResponseMessage(System.Net.HttpStatusCode.InternalServerError);
            var handler = CreateHandler();

            await CreateClient(handler).SendAsync(CreateRequest(), CancellationToken.None);

            Assert.NotNull(_sink.Captured("EXTERNAL-RES"));
            Assert.NotNull(_sink.LastWarning("Non-success status"));
        }

        [Fact]
        public async Task SendAsync_InnerFailure_LogsErrorAndRethrows()
        {
            _inner.Throw = new HttpRequestException("connection refused");
            var handler = CreateHandler();

            await Assert.ThrowsAsync<HttpRequestException>(
                () => CreateClient(handler).SendAsync(CreateRequest(), CancellationToken.None));

            Assert.NotNull(_sink.LastError("EXTERNAL-ERR"));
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

    internal static class LogEventExtensions
    {
        public static object? LiteralValue(this LogEventPropertyValue property) =>
            (property as Serilog.Events.ScalarValue)?.Value;
    }
}
