using InsuranceSite.BackEnd.Common.Exceptions;
using InsuranceSite.BackEnd.Common.Messages;
using Polly.RateLimit;
using Serilog;
using System.Net;
using System.Text.Json;
using System.Text.RegularExpressions;


namespace InsuranceSite.BackEnd.Middlewares
{
    internal sealed class ExceptionHandlingMiddleware
    {
        private static readonly char[] s_lineSeparators = ['\r', '\n'];

        private static readonly JsonSerializerOptions s_jsonOptions = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        };
        private readonly RequestDelegate _next;

        public ExceptionHandlingMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext httpContext)
        {
            try
            {
                await _next(httpContext).ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                ArgumentNullException.ThrowIfNull(httpContext);
                await HandleExceptionAsync(httpContext, ex).ConfigureAwait(false);
            }
        }

        private static string RemoveStackTrace(string message)
        {
            if (string.IsNullOrWhiteSpace(message))
                return message;

            var lines = message.Split(s_lineSeparators, StringSplitOptions.RemoveEmptyEntries)
                               .Where(line => !line.TrimStart().StartsWith("at ", StringComparison.Ordinal))
                               .Where(line => !line.Contains(":line ", StringComparison.Ordinal))
                               .ToList();

            return string.Join(" ", lines);
        }

        private static async Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            if (context.Response.HasStarted)
            {
                Log.Warning("Response already started; cannot handle exception.");
                return;
            }

            var correlationId = context.TraceIdentifier;
            var (status, errorPayload) = GetErrorDetails(exception);

            var errorResponse = new ErrorResponse(
                Title: "خطایی رخ داده است",
                Status: (int)status,
                Error: errorPayload,
                CorrelationId: correlationId
            );

            var jsonOptions = s_jsonOptions;

            context.Response.Clear();
            context.Response.ContentType = "application/json; charset=utf-8";
            context.Response.StatusCode = (int)status;

            await context.Response.WriteAsync(JsonSerializer.Serialize(errorResponse, jsonOptions), context.RequestAborted).ConfigureAwait(false);
        }

        private static (HttpStatusCode status, object errorPayload) GetErrorDetails(Exception exception)
        {
            return exception switch
            {
                FluentValidation.ValidationException fv => (
                    HttpStatusCode.BadRequest,
                    new
                    {
                        errors = fv.Errors
                            .GroupBy(e => e.PropertyName)
                            .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray())
                    }
                ),

                ValidationException or
                BadHttpRequestException or
                ArgumentException or
                InvalidOperationException or
                JsonException or
                NotSupportedException => (
                    HttpStatusCode.BadRequest,
                    new { message = RemoveStackTrace(exception.Message) }
                ),

                NotFoundException => (
                    HttpStatusCode.NotFound,
                    new { message = RemoveStackTrace(exception.Message) }
                ),

                UnauthorizedException => (
                    HttpStatusCode.Unauthorized,
                    new { message = RemoveStackTrace(exception.Message) }
                ),

                ForbiddenException => (
                    HttpStatusCode.Forbidden,
                    new { message = RemoveStackTrace(exception.Message) }
                ),

                RateLimitRejectedException => (
                    HttpStatusCode.TooManyRequests,
                    new { message = CommonMessages.TooManyRequestsRejection }
                ),

                ExternalApiException e => HandleExternalApiException(e),

                _ => (
                    HttpStatusCode.InternalServerError,
                    LogAndReturnInternalError(exception)
                )
            };
        }

        private static (HttpStatusCode status, object errorPayload) HandleExternalApiException(ExternalApiException e)
        {
            var cleanedMessage = CleanExternalApiMessage(e.Message);

            var statusCode = e.StatusCode == HttpStatusCode.InternalServerError && !string.IsNullOrWhiteSpace(cleanedMessage)
                ? HttpStatusCode.BadRequest
                : e.StatusCode;

            return (statusCode, new { message = cleanedMessage });
        }

        private static string CleanExternalApiMessage(string rawMessage)
        {
            if (string.IsNullOrWhiteSpace(rawMessage))
                return rawMessage;

            if (rawMessage.TrimStart().StartsWith('{') && rawMessage.TrimEnd().EndsWith('}'))
            {
                try
                {
                    using var doc = JsonDocument.Parse(rawMessage);
                    if (doc.RootElement.TryGetProperty("Message", out var msgElement))
                    {
                        rawMessage = msgElement.GetString() ?? rawMessage;
                    }
                }
                catch (Exception)
                {
                    // Best-effort extraction of the original message; fall back to rawMessage.
                }
            }

            rawMessage = Regex.Replace(
                rawMessage,
                @"کد پیگیری خطا:\s*\S+[\s\d:/]*",
                "",
                RegexOptions.CultureInvariant,
                TimeSpan.FromMilliseconds(100)
            );

            rawMessage = Regex.Replace(
                rawMessage,
                @"RuleName\s*:\s*\S+",
                "",
                RegexOptions.CultureInvariant | RegexOptions.IgnoreCase,
                TimeSpan.FromMilliseconds(100)
            );

            return RemoveStackTrace(rawMessage).Trim();
        }

        private static object LogAndReturnInternalError(Exception exception)
        {
            Log.Error(exception, "An unhandled exception has occurred.");
            return new { message = ApplicationErrorMessages.UnknownErrorHappened };
        }
    }

    internal sealed record ErrorResponse(string Title, int Status, object Error, string CorrelationId);

    internal static class ExceptionHandlingMiddlewareExtensions
    {
        public static IApplicationBuilder UseExceptionHandlingMiddleware(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<ExceptionHandlingMiddleware>();
        }
    }

}
