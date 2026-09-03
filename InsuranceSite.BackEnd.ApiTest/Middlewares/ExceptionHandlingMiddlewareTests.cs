using InsuranceSite.BackEnd.Common.Exceptions;
using InsuranceSite.BackEnd.Middlewares;

using Microsoft.AspNetCore.Http;

using Polly.RateLimit;

using System.Net;
using System.Text.Json;

using Xunit;

namespace InsuranceSite.BackEnd.ApiTest.Middlewares
{
    public class ExceptionHandlingMiddlewareTests
    {
        private static (ExceptionHandlingMiddleware Sut, HttpContext Context) Create(
            Exception? thrown = null,
            Action<HttpContext>? configure = null)
        {
            var context = new DefaultHttpContext();
            configure?.Invoke(context);
            var sut = new ExceptionHandlingMiddleware(ctx =>
            {
                if (thrown != null) throw thrown;
                return Task.CompletedTask;
            });
            return (sut, context);
        }

        private static async Task<JsonElement> InvokeAndReadBodyAsync(Exception thrown)
        {
            var (sut, context) = Create(thrown);
            context.Response.Body = new MemoryStream();
            await sut.Invoke(context);
            return await ReadResponseJsonAsync(context);
        }

        private static async Task<JsonElement> ReadResponseJsonAsync(HttpContext context)
        {
            context.Response.Body.Position = 0;
            using var reader = new StreamReader(context.Response.Body);
            var json = await reader.ReadToEndAsync();
            return JsonDocument.Parse(json).RootElement;
        }

        private static DefaultHttpContext CreateContextWithBody()
        {
            var context = new DefaultHttpContext();
            context.Response.Body = new MemoryStream();
            return context;
        }

        [Fact]
        public async Task NoException_PassesThrough()
        {
            var (sut, context) = Create();
            await sut.Invoke(context);
            Assert.Equal(StatusCodes.Status200OK, context.Response.StatusCode);
        }

        [Fact]
        public async Task DomainValidationException_Returns400()
        {
            var context = CreateContextWithBody();
            var (sut, _) = Create(new ValidationException("bad input"));
            await sut.Invoke(context);
            Assert.Equal((int)HttpStatusCode.BadRequest, context.Response.StatusCode);
            Assert.Equal("application/json; charset=utf-8", context.Response.ContentType);
        }

        [Fact]
        public async Task FluentValidationException_Returns400WithGroupedErrors()
        {
            var context = CreateContextWithBody();
            var failures = new List<FluentValidation.Results.ValidationFailure>
            {
                new("UserName", "required"),
                new("UserName", "too short"),
                new("AppId", "must be > 0")
            };
            var (sut, _) = Create(new FluentValidation.ValidationException(failures));
            await sut.Invoke(context);

            Assert.Equal((int)HttpStatusCode.BadRequest, context.Response.StatusCode);
            var json = await ReadResponseJsonAsync(context);
            var errors = json.GetProperty("error").GetProperty("errors");
            Assert.Equal(2, errors.GetProperty("UserName").GetArrayLength());
            Assert.Equal(1, errors.GetProperty("AppId").GetArrayLength());
        }

        [Theory]
        [InlineData(typeof(ArgumentException))]
        [InlineData(typeof(InvalidOperationException))]
        [InlineData(typeof(NotSupportedException))]
        [InlineData(typeof(JsonException))]
        public async Task BadRequestExceptionTypes_Return400(Type exceptionType)
        {
            var exception = (Exception)Activator.CreateInstance(exceptionType, "boom")!;
            var context = CreateContextWithBody();
            var (sut, _) = Create(exception);
            await sut.Invoke(context);
            Assert.Equal((int)HttpStatusCode.BadRequest, context.Response.StatusCode);
        }

        [Fact]
        public async Task BadRequestMessage_StackTraceLinesRemoved()
        {
            var root = await InvokeAndReadBodyAsync(new ArgumentException("boom\n   at Foo.Bar()\nat System.Baz\n   at Qux.Quux()\ndone"));
            var message = root.GetProperty("error").GetProperty("message").GetString();
            Assert.DoesNotContain("at", message);
            Assert.Contains("boom", message);
            Assert.Contains("done", message);
        }

        [Fact]
        public async Task NotFoundException_Returns404()
        {
            var context = CreateContextWithBody();
            var (sut, _) = Create(new NotFoundException("nope"));
            await sut.Invoke(context);
            Assert.Equal((int)HttpStatusCode.NotFound, context.Response.StatusCode);
        }

        [Fact]
        public async Task UnauthorizedException_Returns401()
        {
            var context = CreateContextWithBody();
            var (sut, _) = Create(new UnauthorizedException("denied"));
            await sut.Invoke(context);
            Assert.Equal((int)HttpStatusCode.Unauthorized, context.Response.StatusCode);
        }

        [Fact]
        public async Task ForbiddenException_Returns403()
        {
            var context = CreateContextWithBody();
            var (sut, _) = Create(new ForbiddenException("forbidden"));
            await sut.Invoke(context);
            Assert.Equal((int)HttpStatusCode.Forbidden, context.Response.StatusCode);
        }

        [Fact]
        public async Task RateLimitRejectedException_Returns429()
        {
            var context = CreateContextWithBody();
            var (sut, _) = Create(new RateLimitRejectedException("rate limited"));
            await sut.Invoke(context);
            Assert.Equal((int)HttpStatusCode.TooManyRequests, context.Response.StatusCode);
        }

        [Fact]
        public async Task ExternalApiException_500WithMessage_PromotedTo400()
        {
            var context = CreateContextWithBody();
            var (sut, _) = Create(new ExternalApiException(HttpStatusCode.InternalServerError, "upstream failed"));
            await sut.Invoke(context);
            Assert.Equal((int)HttpStatusCode.BadRequest, context.Response.StatusCode);
        }

        [Fact]
        public async Task ExternalApiException_OtherStatusCode_Preserved()
        {
            var context = CreateContextWithBody();
            var (sut, _) = Create(new ExternalApiException(HttpStatusCode.ServiceUnavailable, "unavailable"));
            await sut.Invoke(context);
            Assert.Equal((int)HttpStatusCode.ServiceUnavailable, context.Response.StatusCode);
        }

        [Fact]
        public async Task ExternalApiException_TrackingCodeRemoved()
        {
            var root = await InvokeAndReadBodyAsync(
                new ExternalApiException(HttpStatusCode.InternalServerError, "خطا رخ داد کد پیگیری خطا: 123456 2026/01/01 10:20"));
            var message = root.GetProperty("error").GetProperty("message").GetString();
            Assert.DoesNotContain("123456", message);
            Assert.Contains("خطا رخ داد", message);
        }

        [Fact]
        public async Task ExternalApiException_RuleNameRemoved()
        {
            var root = await InvokeAndReadBodyAsync(
                new ExternalApiException(HttpStatusCode.InternalServerError, "خطا RuleName : SomeRule tail"));
            var message = root.GetProperty("error").GetProperty("message").GetString();
            Assert.DoesNotContain("SomeRule", message);
            Assert.Contains("خطا", message);
        }

        [Fact]
        public async Task ExternalApiException_JsonMessageUnwrapped()
        {
            var root = await InvokeAndReadBodyAsync(
                new ExternalApiException(HttpStatusCode.InternalServerError, "{\"Message\":\"inner message\"}"));
            var message = root.GetProperty("error").GetProperty("message").GetString();
            Assert.Equal("inner message", message);
        }

        [Fact]
        public async Task UnhandledException_Returns500WithGenericMessage()
        {
            var context = CreateContextWithBody();
            var (sut, _) = Create(new Exception("secret internals"));
            await sut.Invoke(context);
            Assert.Equal((int)HttpStatusCode.InternalServerError, context.Response.StatusCode);
            var json = await ReadResponseJsonAsync(context);
            Assert.DoesNotContain("secret", json.GetProperty("error").GetProperty("message").GetString());
        }

        [Fact]
        public async Task ErrorPayload_ContainsTitleStatusCorrelationId()
        {
            var context = CreateContextWithBody();
            context.TraceIdentifier = "corr-42";
            var (sut, _) = Create(new NotFoundException("nope"));
            await sut.Invoke(context);
            var json = await ReadResponseJsonAsync(context);
            Assert.Equal(404, json.GetProperty("status").GetInt32());
            Assert.Equal("corr-42", json.GetProperty("correlationId").GetString());
            Assert.False(string.IsNullOrEmpty(json.GetProperty("title").GetString()));
        }

    }
}
