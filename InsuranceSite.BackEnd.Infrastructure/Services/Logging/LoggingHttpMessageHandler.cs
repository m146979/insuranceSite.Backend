
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;


using System.Text.Json;
using System.Text.Json.Nodes;
using System.Threading;

using Microsoft.AspNetCore.Http;
using Serilog;
using Serilog.Context;
using Serilog.Events;

namespace InsuranceSite.BackEnd.Infrastructure.Logging
{
    public sealed class LoggingHttpMessageHandler : DelegatingHandler
    {
        private const string EmptyStringConst = "Empty";
        private const string RequestIdHeader = "X-Request-ID";
        private const string CorrelationIdHeader = "X-Correlation-ID";

        private static readonly HashSet<string> SensitiveHeaders = new(StringComparer.OrdinalIgnoreCase)
        {
            "Authorization",
            "Cookie",
            "Set-Cookie",
            "x-api-key",
            "api-key",
            "apptoken",
            "authenticationtoken",
            "username",
            "password"
        };

        private static readonly HashSet<string> SensitiveJsonKeys = new(StringComparer.OrdinalIgnoreCase)
        {
            "password",
            "pass",
            "pwd",
            "token",
            "access_token",
            "refresh_token",
            "id_token",
            "client_secret",
            "api_key",
            "apikey",
            "authorization"
        };

        private static readonly HashSet<string> TextualMediaTypes = new(StringComparer.OrdinalIgnoreCase)
        {
            "application/json",
            "application/problem+json",
            "application/xml",
            "text/plain",
            "text/json",
            "text/xml",
            "application/x-www-form-urlencoded"
        };

        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly int _maxBodyBytes;

        public LoggingHttpMessageHandler(IHttpContextAccessor httpContextAccessor, int maxBodyBytes = 64 * 1024)
        {
            ArgumentNullException.ThrowIfNull(httpContextAccessor);
            _httpContextAccessor = httpContextAccessor;
            _maxBodyBytes = maxBodyBytes <= 0 ? 64 * 1024 : maxBodyBytes;
        }

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            ArgumentNullException.ThrowIfNull(request);
            return SendCoreAsync(request, cancellationToken);
        }

        private async Task<HttpResponseMessage> SendCoreAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var (requestId, correlationId) = GetOrCreateIds();
            EnsureOutgoingHeaders(request, requestId, correlationId);

            var sw = Stopwatch.StartNew();

            var requestHeaders = CaptureHeaders(request.Headers);
            if (request.Content?.Headers != null)
            {
                foreach (var h in request.Content.Headers)
                    requestHeaders[h.Key] = SanitizeHeaderValues(h.Key, h.Value);
            }

            var (requestBody, requestBodyNote) = await TryCaptureRequestBodyAsync(request, cancellationToken).ConfigureAwait(false);

            using (LogContext.PushProperty("RequestId", requestId))
            using (LogContext.PushProperty("CorrelationId", correlationId))
            using (LogContext.PushProperty("ExternalRequestUri", request.RequestUri?.ToString()))
            using (LogContext.PushProperty("ExternalRequestMethod", request.Method.Method))
            using (LogContext.PushProperty("ExternalRequestHeaders", requestHeaders, true))
            using (LogContext.PushProperty("ExternalRequestBody", requestBody, true))
            using (LogContext.PushProperty("ExternalRequestBodyNote", requestBodyNote))
            {
                Log.Information(
                    "EXTERNAL-REQ-{RequestId}: HTTP {Method} {Uri}",
                    requestId,
                    request.Method.Method,
                    request.RequestUri);

                try
                {
                    var response = await base.SendAsync(request, cancellationToken).ConfigureAwait(false);
                    sw.Stop();

                    var responseHeaders = CaptureHeaders(response.Headers);
                    if (response.Content?.Headers != null)
                    {
                        foreach (var h in response.Content.Headers)
                            responseHeaders[h.Key] = SanitizeHeaderValues(h.Key, h.Value);
                    }

                    var (responseBody, responseBodyNote) = await TryCaptureResponseBodyAsync(response, cancellationToken).ConfigureAwait(false);

                    using (LogContext.PushProperty("ExternalResponseStatusCode", (int)response.StatusCode))
                    using (LogContext.PushProperty("ExternalRequestDurationMs", sw.ElapsedMilliseconds))
                    using (LogContext.PushProperty("ExternalResponseHeaders", responseHeaders, true))
                    using (LogContext.PushProperty("ExternalResponseBody", responseBody, true))
                    using (LogContext.PushProperty("ExternalResponseBodyNote", responseBodyNote))
                    {
                        Log.Information(
                            "EXTERNAL-RES-{RequestId}: HTTP {Method} {Uri} -> {StatusCode} in {DurationMs} ms",
                            requestId,
                            request.Method.Method,
                            request.RequestUri,
                            (int)response.StatusCode,
                            sw.ElapsedMilliseconds);

                        if ((int)response.StatusCode >= 400)
                        {
                            Log.Warning(
                                "EXTERNAL-RES-{RequestId}: Non-success status {StatusCode} for HTTP {Method} {Uri}",
                                requestId,
                                (int)response.StatusCode,
                                request.Method.Method,
                                request.RequestUri);
                        }
                    }

                    return response;
                }
                catch (Exception ex)
                {
                    sw.Stop();

                    using (LogContext.PushProperty("ExternalRequestDurationMs", sw.ElapsedMilliseconds))
                    using (LogContext.PushProperty("ExternalRequestException", ex.GetType().Name))
                    {
                        Log.Error(
                            ex,
                            "EXTERNAL-ERR-{RequestId}: HTTP {Method} {Uri} failed after {DurationMs} ms",
                            requestId,
                            request.Method.Method,
                            request.RequestUri,
                            sw.ElapsedMilliseconds);
                    }

                    throw;
                }
            }
        }

        private (string RequestId, string CorrelationId) GetOrCreateIds()
        {
            var ctx = _httpContextAccessor.HttpContext;

            var requestId = ResolveRequestId(ctx);
            var correlationId =
                ctx?.Request.Headers.TryGetValue(CorrelationIdHeader, out var cid) == true && !string.IsNullOrWhiteSpace(cid.ToString())
                    ? cid.ToString()
                    : requestId;

            return (requestId, correlationId);
        }

        private static string ResolveRequestId(HttpContext? ctx)
        {
            if (ctx?.Request.Headers.TryGetValue(RequestIdHeader, out var rid) == true
                && !string.IsNullOrWhiteSpace(rid.ToString()))
            {
                return rid.ToString()!;
            }

            return ctx?.TraceIdentifier?.Length > 0 ? ctx.TraceIdentifier : Guid.NewGuid().ToString("N");
        }

        private static void EnsureOutgoingHeaders(HttpRequestMessage request, string requestId, string correlationId)
        {
            if (!request.Headers.Contains(RequestIdHeader))
                request.Headers.TryAddWithoutValidation(RequestIdHeader, requestId);

            if (!request.Headers.Contains(CorrelationIdHeader))
                request.Headers.TryAddWithoutValidation(CorrelationIdHeader, correlationId);
        }

        private static Dictionary<string, IEnumerable<string>> CaptureHeaders(System.Net.Http.Headers.HttpHeaders headers)
        {
            var result = new Dictionary<string, IEnumerable<string>>(StringComparer.OrdinalIgnoreCase);

            foreach (var header in headers)
                result[header.Key] = SanitizeHeaderValues(header.Key, header.Value);

            return result;
        }

        private static IEnumerable<string> SanitizeHeaderValues(string key, IEnumerable<string> values)
        {
            if (SensitiveHeaders.Contains(key))
                return new[] { "[REDACTED]" };

            return values;
        }

        private async Task<(string Body, string Note)> TryCaptureRequestBodyAsync(HttpRequestMessage request, CancellationToken ct)
        {
            if (!Log.IsEnabled(LogEventLevel.Debug))
                return (string.Empty, "Skipped:LogLevel");

            if (request.Content == null)
                return (string.Empty, EmptyStringConst);

            var mediaType = request.Content.Headers.ContentType?.MediaType;
            if (!IsTextual(mediaType))
                return (string.Empty, "Skipped:NonTextContentType");

            var len = request.Content.Headers.ContentLength;
            if (len == null)
                return (string.Empty, "Skipped:UnknownLength");

            if (len.Value == 0)
                return (string.Empty, EmptyStringConst);

            if (len.Value > _maxBodyBytes)
                return (string.Empty, $"Skipped:TooLarge({_maxBodyBytes})");

            var original = request.Content;
            var bytes = await original.ReadAsByteArrayAsync(ct).ConfigureAwait(false);

            var clone = new ByteArrayContent(bytes);
            foreach (var h in original.Headers)
                clone.Headers.TryAddWithoutValidation(h.Key, h.Value);

            request.Content = clone;
            original.Dispose();

            var text = DecodeUtf8(bytes);
            return (SanitizeBody(text), "Captured");
        }

        private async Task<(string Body, string Note)> TryCaptureResponseBodyAsync(HttpResponseMessage response, CancellationToken ct)
        {
            if (!Log.IsEnabled(LogEventLevel.Debug))
                return (string.Empty, "Skipped:LogLevel");

            if (response.Content == null)
                return (string.Empty, EmptyStringConst);

            var mediaType = response.Content.Headers.ContentType?.MediaType;
            if (!IsTextual(mediaType))
                return (string.Empty, "Skipped:NonTextContentType");

            var len = response.Content.Headers.ContentLength;
            if (len == null)
                return (string.Empty, "Skipped:UnknownLength");

            if (len.Value == 0)
                return (string.Empty, EmptyStringConst);

            if (len.Value > _maxBodyBytes)
                return (string.Empty, $"Skipped:TooLarge({_maxBodyBytes})");

            var original = response.Content;
            var bytes = await original.ReadAsByteArrayAsync(ct).ConfigureAwait(false);

            var clone = new ByteArrayContent(bytes);
            foreach (var h in original.Headers)
                clone.Headers.TryAddWithoutValidation(h.Key, h.Value);

            response.Content = clone;
            original.Dispose();

            var text = DecodeUtf8(bytes);
            return (SanitizeBody(text), "Captured");
        }

        private static bool IsTextual(string? mediaType)
        {
            if (string.IsNullOrWhiteSpace(mediaType))
                return false;

            if (TextualMediaTypes.Contains(mediaType))
                return true;

            if (mediaType.StartsWith("text/", StringComparison.OrdinalIgnoreCase))
                return true;

            if (mediaType.EndsWith("+json", StringComparison.OrdinalIgnoreCase))
                return true;

            if (mediaType.EndsWith("+xml", StringComparison.OrdinalIgnoreCase))
                return true;

            return false;
        }

        private static string DecodeUtf8(byte[] bytes)
        {
            try { return Encoding.UTF8.GetString(bytes); }
            catch { return "[unreadable]"; }
        }

        private static string SanitizeBody(string body)
        {
            if (string.IsNullOrWhiteSpace(body))
                return "[empty]";

            var trimmed = body.Trim();
            if (trimmed.Length > 4000)
                trimmed = string.Concat(trimmed.AsSpan(0, 4000), "...[truncated]");

            if (!LooksLikeJson(trimmed))
                return trimmed;

            try
            {
                var node = JsonNode.Parse(trimmed);
                if (node == null)
                    return trimmed;

                RedactJson(node);
                return node.ToJsonString(new JsonSerializerOptions { WriteIndented = false });
            }
            catch
            {
                return trimmed;
            }
        }

        private static bool LooksLikeJson(string s)
        {
            if (string.IsNullOrWhiteSpace(s))
                return false;

            s = s.TrimStart();
            return s.StartsWith('{') || s.StartsWith('[');
        }

        private static void RedactJson(JsonNode node)
        {
            if (node is JsonObject obj)
            {
                foreach (var key in obj.Select(kvp => kvp.Key).ToList())
                {
                    if (SensitiveJsonKeys.Contains(key))
                    {
                        obj[key] = "[REDACTED]";
                        continue;
                    }

                    var child = obj[key];
                    if (child != null)
                        RedactJson(child);
                }
            }
            else if (node is JsonArray arr)
            {
                foreach (var child in arr.Where(child => child != null))
                {
                    RedactJson(child!);
                }
            }
        }
    }
}
