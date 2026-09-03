using InsuranceSite.BackEnd.Common.Utilities.Web;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Primitives;
using Serilog;
using Serilog.Context;

using System.Buffers;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;

using System.Text.Json;
using System.Text;
using System.Text.Json.Nodes;


namespace InsuranceSite.BackEnd.Middlewares
{
    internal sealed class LogRequestMiddleware
    {
        private const string RequestIdHeader = "X-Request-ID";
        private const string CorrelationIdHeader = "X-Correlation-ID";

        private static readonly HashSet<string> SensitiveJsonKeys = new(StringComparer.OrdinalIgnoreCase)
        {
        };

        private static readonly HashSet<string> TextualMediaTypes = new(StringComparer.OrdinalIgnoreCase)
        {
            "application/json", "application/problem+json", "application/xml", "text/plain", "text/json", "text/xml", "application/x-www-form-urlencoded"
        };

        private readonly RequestDelegate _next;
        private readonly IUserAgentParser _userAgentParser;
        private readonly IRequestBodyReader _requestBodyReader;
        private readonly IResponseBodyReader _responseBodyReader;
        private readonly int _maxBodyBytes;

        public LogRequestMiddleware(
            RequestDelegate next,
            IUserAgentParser userAgentParser,
            IRequestBodyReader requestBodyReader,
            IResponseBodyReader responseBodyReader,
            int maxBodyBytes = 64 * 1024)
        {
            ArgumentNullException.ThrowIfNull(next);
            _next = next;
            ArgumentNullException.ThrowIfNull(userAgentParser);
            _userAgentParser = userAgentParser;
            ArgumentNullException.ThrowIfNull(requestBodyReader);
            _requestBodyReader = requestBodyReader;
            ArgumentNullException.ThrowIfNull(responseBodyReader);
            _responseBodyReader = responseBodyReader;
            _maxBodyBytes = maxBodyBytes <= 0 ? 64 * 1024 : maxBodyBytes;
        }

        public Task Invoke(HttpContext context)
        {
            ArgumentNullException.ThrowIfNull(context);
            return InvokeCoreAsync(context);
        }

        private async Task InvokeCoreAsync(HttpContext context)
        {
            var requestId = GetOrCreateHeader(context.Request.Headers, RequestIdHeader, context.TraceIdentifier);
            var correlationId = GetOrCreateHeader(context.Request.Headers, CorrelationIdHeader, requestId);
            var startTimestamp = Stopwatch.GetTimestamp();

            context.Response.Headers[RequestIdHeader] = requestId;
            context.Response.Headers[CorrelationIdHeader] = correlationId;

            if (IsSwaggerPath(context.Request.Path))
            {
                await _next(context).ConfigureAwait(false);
                return;
            }

            var requestInfo = ExtractRequestInfo(context);
            var browserInfo = ExtractBrowserInfo(requestInfo.UserAgent);
            var userName = context.User?.Identity?.Name ?? "Anonymous";
            var corpId = context.User?.FindFirst("CorpId")?.Value ?? "N/A";

            var originalBodyStream = context.Response.Body;
            bool captureResponse = _responseBodyReader.ShouldCaptureBody(requestInfo.Path);
            await using var responseBodyStream = captureResponse
                ? new BoundedResponseBodyCaptureStream(originalBodyStream, _maxBodyBytes)
                : null;

            if (responseBodyStream != null)
                context.Response.Body = responseBodyStream;

            using (LogContext.PushProperty("RequestId", requestId))
            using (LogContext.PushProperty("CorrelationId", correlationId))
            using (LogContext.PushProperty("RequestPath", requestInfo.Path))
            using (LogContext.PushProperty("HttpMethod", requestInfo.HttpMethod))
            using (LogContext.PushProperty("ClientIP", requestInfo.IpAddress))
            using (LogContext.PushProperty("RequestHost", requestInfo.Host))
            using (LogContext.PushProperty("UserAgent", requestInfo.UserAgent))
            using (LogContext.PushProperty("BrowserName", browserInfo.BrowserName))
            using (LogContext.PushProperty("BrowserVersion", browserInfo.BrowserVersion))
            using (LogContext.PushProperty("OS", browserInfo.OperatingSystem))
            using (LogContext.PushProperty("UserName", userName))
            using (LogContext.PushProperty("CorpId", corpId))
            {
                Log.Information("REQ-{RequestId}: HTTP {HttpMethod} {RequestPath} - User: {UserName}", requestId, requestInfo.HttpMethod, requestInfo.Path, userName);

                await LogRequestBodyIfNeeded(context, requestInfo.Path, requestId).ConfigureAwait(false);
                await ExecuteRequestWithLogging(context, requestInfo, startTimestamp, context.User?.Identity?.IsAuthenticated ?? false, responseBodyStream, originalBodyStream, requestId, captureResponse).ConfigureAwait(false);
            }
        }

        private Task LogRequestBodyIfNeeded(HttpContext context, string path, string requestId)
        {
            ArgumentNullException.ThrowIfNull(context);
            ArgumentNullException.ThrowIfNull(path);
            if (!_requestBodyReader.ShouldCaptureBody(path)) return Task.CompletedTask;

            return LogRequestBodyIfNeededAsync(context, path, requestId);
        }

        private async Task LogRequestBodyIfNeededAsync(HttpContext context, string path, string requestId)
        {
            var (requestBody, _) = await TryReadRequestBodyAsync(context).ConfigureAwait(false);
            if (!string.IsNullOrEmpty(requestBody))
            {
                Log.Debug("REQ-{RequestId}: Request body for {RequestPath}: {RequestBody}", requestId, path, requestBody);
            }
        }

        private async Task ExecuteRequestWithLogging(
            HttpContext context,
            RequestInfo requestInfo,
            long startTimestamp,
            bool isAuthenticated,
            BoundedResponseBodyCaptureStream? responseBodyStream,
            Stream originalBodyStream,
            string requestId,
            bool captureResponseBody)
        {
            try
            {
                await _next(context).ConfigureAwait(false);

                var elapsedMs = GetElapsedMilliseconds(startTimestamp);
                Log.Information("Inbound HTTP response {HttpMethod} {RequestPath} ({AuthType}) -> {StatusCode} in {DurationMs} ms",
                    requestInfo.HttpMethod, requestInfo.Path, isAuthenticated ? "Authenticated" : "Anonymous", context.Response.StatusCode, elapsedMs);

                if (captureResponseBody && responseBodyStream != null)
                {
                    var bodyText = responseBodyStream.GetCapturedText();
                    var sanitized = SanitizeBody(bodyText);
                    Log.Debug("RES-{RequestId}: Captured response body: {ResponseBody}", requestId, sanitized);
                }
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Inbound HTTP request failed after {DurationMs} ms", GetElapsedMilliseconds(startTimestamp));
                throw;
            }
            finally
            {
                if (captureResponseBody)
                {
                    context.Response.Body = originalBodyStream;
                }
            }
        }

        private async Task<(string Body, string Note)> TryReadRequestBodyAsync(HttpContext context)
        {
            if (context.Request.ContentLength == null) return (string.Empty, "Skipped:UnknownLength");
            if (context.Request.ContentLength == 0) return (string.Empty, "Empty");
            if (context.Request.ContentLength > _maxBodyBytes) return (string.Empty, $"Skipped:TooLarge({_maxBodyBytes})");
            if (!IsTextual(context.Request.ContentType)) return (string.Empty, "Skipped:NonTextContentType");

            context.Request.EnableBuffering();
            context.Request.Body.Position = 0;

            using var reader = new StreamReader(context.Request.Body, encoding: Encoding.UTF8, detectEncodingFromByteOrderMarks: false, bufferSize: 1024, leaveOpen: true);
            var text = await reader.ReadToEndAsync(context.RequestAborted).ConfigureAwait(false);
            context.Request.Body.Position = 0;

            return (SanitizeBody(text), "Captured");
        }

        private static RequestInfo ExtractRequestInfo(HttpContext context) => new()
        {
            Path = context.Request.Path.ToString(),
            HttpMethod = context.Request.Method,
            IpAddress = context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            UserAgent = context.Request.Headers.UserAgent.ToString(),
            Host = context.Request.Host.ToString()
        };

        private BrowserInfo ExtractBrowserInfo(string userAgent) => new()
        {
            BrowserName = _userAgentParser.GetBrowserName(userAgent),
            BrowserVersion = _userAgentParser.GetBrowserVersion(userAgent),
            OperatingSystem = _userAgentParser.GetOperatingSystem(userAgent)
        };

        private static bool IsSwaggerPath(PathString path)
        {
            var p = path.ToString();
            return p.StartsWith("/swagger", StringComparison.OrdinalIgnoreCase) || p.EndsWith(".yaml", StringComparison.OrdinalIgnoreCase) || p.Contains("swagger.json", StringComparison.OrdinalIgnoreCase);
        }

        private static string GetOrCreateHeader(IHeaderDictionary headers, string name, string fallback)
        {
            if (headers.TryGetValue(name, out StringValues value) && !StringValues.IsNullOrEmpty(value)) return value.ToString();
            return !string.IsNullOrWhiteSpace(fallback) ? fallback : Guid.NewGuid().ToString("N");
        }

        private static double GetElapsedMilliseconds(long startTimestamp)
        {
            var elapsed = Stopwatch.GetTimestamp() - startTimestamp;
            return elapsed * 1000.0 / Stopwatch.Frequency;
        }

        private static bool IsTextual(string? contentType)
        {
            if (string.IsNullOrWhiteSpace(contentType)) return false;
            var mediaType = contentType.Split(';', 2)[0].Trim();
            return TextualMediaTypes.Contains(mediaType) || mediaType.StartsWith("text/", StringComparison.OrdinalIgnoreCase) || mediaType.EndsWith("+json", StringComparison.OrdinalIgnoreCase) || mediaType.EndsWith("+xml", StringComparison.OrdinalIgnoreCase);
        }



        private static string SanitizeBody(string body)
        {
            if (string.IsNullOrWhiteSpace(body)) return "[empty]";

            var trimmed = body.Trim();

            if (trimmed.Length > 100000)
            {
                return string.Concat(trimmed.AsSpan(0, 4000), "...[truncated-too-large]");
            }

            if (!LooksLikeJson(trimmed))
            {
                return TruncateIfNeeded(trimmed, 4000);
            }

            try
            {
                var node = JsonNode.Parse(trimmed);
                if (node == null) return TruncateIfNeeded(trimmed, 4000);

                RedactJson(node);
                var sanitized = node.ToJsonString(new JsonSerializerOptions { WriteIndented = false });
                return TruncateIfNeeded(sanitized, 4000);
            }
            catch (JsonException)
            {
                return TruncateIfNeeded(trimmed, 4000);
            }
            catch
            {
                return TruncateIfNeeded(trimmed, 4000);
            }
        }

        private static string TruncateIfNeeded(string text, int maxLength = 4000)
        {
            return text.Length > maxLength
                ? string.Concat(text.AsSpan(0, maxLength), "...[truncated]")
                : text;
        }

        private static bool LooksLikeJson(string s)
        {
            if (string.IsNullOrWhiteSpace(s)) return false;
            s = s.TrimStart();
            return s.StartsWith('{') || s.StartsWith('[');
        }

        private static void RedactJson(JsonNode? node)
        {
            if (node is null)
                return;

            if (node is JsonObject obj)
            {
                foreach (var key in obj.Select(kvp => kvp.Key).ToList())
                {
                    if (SensitiveJsonKeys.Contains(key)) { obj[key] = "[REDACTED]"; continue; }
                    var child = obj[key];
                    if (child != null) RedactJson(child);
                }
            }
            else if (node is JsonArray arr)
            {
                foreach (var child in arr.Where(child => child != null))
                {
                    RedactJson(child);
                }
            }
        }

        private sealed class BoundedResponseBodyCaptureStream : Stream
        {
#pragma warning disable CA2213 // _inner is owned by the caller (ASP.NET Core), not by this wrapper
            private readonly Stream _inner;
#pragma warning restore CA2213
            private readonly MemoryStream _captured = new();
            private readonly int _maxBytes;
            private bool _truncated;

            public BoundedResponseBodyCaptureStream(Stream inner, int maxBytes)
            {
                ArgumentNullException.ThrowIfNull(inner);
                _inner = inner;
                _maxBytes = maxBytes <= 0 ? 64 * 1024 : maxBytes;
            }

            public override bool CanRead => false;
            public override bool CanSeek => false;
            public override bool CanWrite => _inner.CanWrite;
            public override long Length => _inner.Length;

            public override long Position
            {
                get => _inner.Position;
                set => throw new NotSupportedException();
            }

            public string GetCapturedText()
            {
                if (_captured.Length == 0)
                    return "[empty]";

                var text = Encoding.UTF8.GetString(_captured.ToArray());
                return _truncated ? text + "...[truncated]" : text;
            }

            public override void Flush() => _inner.Flush();

            public override Task FlushAsync(System.Threading.CancellationToken cancellationToken) =>
                _inner.FlushAsync(cancellationToken);

            public override int Read(byte[] buffer, int offset, int count) =>
                throw new NotSupportedException();

            public override long Seek(long offset, SeekOrigin origin) =>
                throw new NotSupportedException();

            public override void SetLength(long value) => _inner.SetLength(value);

            public override void Write(byte[] buffer, int offset, int count)
            {
                Capture(buffer.AsSpan(offset, count));
                _inner.Write(buffer, offset, count);
            }

            public override async Task WriteAsync(byte[] buffer, int offset, int count, System.Threading.CancellationToken cancellationToken)
            {
                Capture(buffer.AsSpan(offset, count));
                await _inner.WriteAsync(buffer.AsMemory(offset, count), cancellationToken).ConfigureAwait(false);
            }

            public override async ValueTask WriteAsync(ReadOnlyMemory<byte> buffer, System.Threading.CancellationToken cancellationToken = default)
            {
                Capture(buffer.Span);
                await _inner.WriteAsync(buffer, cancellationToken).ConfigureAwait(false);
            }

            private void Capture(ReadOnlySpan<byte> buffer)
            {
                var remaining = _maxBytes - (int)_captured.Length;
                if (remaining <= 0)
                {
                    _truncated = true;
                    return;
                }

                var toCapture = Math.Min(remaining, buffer.Length);
                _captured.Write(buffer[..toCapture]);
                if (toCapture < buffer.Length)
                    _truncated = true;
            }

            protected override void Dispose(bool disposing)
            {
                if (disposing)
                    _captured.Dispose();

                base.Dispose(disposing);
            }
        }

        internal sealed class RequestInfo
        {
            public string Path { get; set; } = string.Empty;
            public string HttpMethod { get; set; } = string.Empty;
            public string IpAddress { get; set; } = string.Empty;
            public string UserAgent { get; set; } = string.Empty;
            public string Host { get; set; } = string.Empty;
        }

        internal sealed class BrowserInfo
        {
            public string BrowserName { get; set; } = string.Empty;
            public string BrowserVersion { get; set; } = string.Empty;
            public string OperatingSystem { get; set; } = string.Empty;
        }

        internal interface IRequestBodyReader { bool ShouldCaptureBody(string path); }
        internal interface IResponseBodyReader { bool ShouldCaptureBody(string path); }
    }
}
