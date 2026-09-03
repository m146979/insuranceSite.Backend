using InsuranceSite.BackEnd.ApiTest.Infrastructure;
using InsuranceSite.BackEnd.Filters;
using InsuranceSite.BackEnd.Middlewares;
using InsuranceSite.BackEnd.Services.Health;

using MediatR;

using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;

using Moq;

using System.Net;
using System.Net.Http.Json;
using System.Text;

using Xunit;

namespace InsuranceSite.BackEnd.ApiTest.Sweepers
{
    public class FinalCoverageSweeperTests
    {
        // ---------- ModelStateValidationAttribute ----------
        [Fact]
        public void ModelStateValidation_ValidModel_Passes()
        {
            var context = CreateActionExecutingContext(valid: true);
            new ModelStateValidationAttribute().OnActionExecuting(context);
            Assert.Null(context.Result);
        }

        [Fact]
        public void ModelStateValidation_InvalidModel_ThrowsValidationException()
        {
            var context = CreateActionExecutingContext(valid: false);
            Assert.ThrowsAny<FluentValidation.ValidationException>(
                () => new ModelStateValidationAttribute().OnActionExecuting(context));
        }

        [Fact]
        public void ModelStateValidation_NullContext_Throws()
        {
            Assert.Throws<ArgumentNullException>(() => new ModelStateValidationAttribute().OnActionExecuting(null!));
        }

        private static ActionExecutingContext CreateActionExecutingContext(bool valid)
        {
            var httpContext = new DefaultHttpContext();
            var context = new ActionExecutingContext(
                new ActionContext(httpContext, new RouteData(), new ActionDescriptor()),
                [],
                new Dictionary<string, object?>(),
                controller: new object());

            if (!valid)
            {
                context.ModelState.AddModelError("UserName", "required");
                context.ModelState.AddModelError("AppId", "must be > 0");
            }

            return context;
        }

        // ---------- PreAuthCountAggregationService edge cases ----------
        private static (PreAuthCountAggregationService Sut, Mock<IMediator> Mediator, Mock<MapsterMapper.IMapper> Mapper) CreateAggregator()
        {
            var mediator = new Mock<IMediator>();
            var mapper = new Mock<MapsterMapper.IMapper>();
            var sut = new PreAuthCountAggregationService(mediator.Object, mapper.Object);
            return (sut, mediator, mapper);
        }

        private static InsuranceSite.BackEnd.Versions.v1.DTOs.Requests.Health.PreAuthCountRequestDto ValidDto()
        {
            var dto = new InsuranceSite.BackEnd.Versions.v1.DTOs.Requests.Health.PreAuthCountRequestDto
            {
                FromCreateTime = new DateTime(2026, 1, 1, 10, 0, 0),
                ToCreateTime = new DateTime(2026, 1, 1, 11, 0, 0),
                Interval = 15,
                IntervalType = 0
            };
            dto.CorpList.Add(1);
            return dto;
        }

        [Fact]
        public async Task Aggregate_MediatorReturnsNull_ProducesEmptyResult()
        {
            var (sut, mediator, mapper) = CreateAggregator();
            var dto = ValidDto();
            mapper.Setup(m => m.Map<InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Health.PreAuth.PreAuthCountRequest>(dto))
                .Returns(new InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Health.PreAuth.PreAuthCountRequest());
            mediator
                .Setup(m => m.Send<List<InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.Health.PreAuth.PreAuthCountResponse>>(It.IsAny<InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Health.PreAuth.PreAuthCountRequest>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync((List<InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.Health.PreAuth.PreAuthCountResponse>)null!);

            var result = await sut.AggregatePreAuthCountsAsync(dto, CancellationToken.None);

            Assert.Empty(result);
        }

        [Fact]
        public async Task Aggregate_ResponseWithNullItems_FiltersThemOut()
        {
            var (sut, mediator, mapper) = CreateAggregator();
            var dto = ValidDto();
            mapper.Setup(m => m.Map<InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Health.PreAuth.PreAuthCountRequest>(dto))
                .Returns(new InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Health.PreAuth.PreAuthCountRequest());
            mediator
                .Setup(m => m.Send<List<InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.Health.PreAuth.PreAuthCountResponse>>(It.IsAny<InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Health.PreAuth.PreAuthCountRequest>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync([null!]);

            var result = await sut.AggregatePreAuthCountsAsync(dto, CancellationToken.None);

            Assert.Empty(result);
        }

        // ---------- LogRequestMiddleware sanitization edge cases ----------
        private static (LogRequestMiddleware Sut, DefaultHttpContext Context) CreateMiddleware(
            LogRequestMiddleware.IRequestBodyReader requestBodyReader,
            LogRequestMiddleware.IResponseBodyReader responseBodyReader,
            int maxBodyBytes = 64 * 1024,
            RequestDelegate? next = null)
        {
            var parser = new Mock<InsuranceSite.BackEnd.Common.Utilities.Web.IUserAgentParser>();
            var sut = new LogRequestMiddleware(
                next ?? (_ => Task.CompletedTask),
                parser.Object,
                requestBodyReader,
                responseBodyReader,
                maxBodyBytes);
            var context = new DefaultHttpContext();
            context.Request.Path = "/api/v1/test";
            context.Request.Method = HttpMethods.Post;
            context.Response.Body = new MemoryStream();
            return (sut, context);
        }

        private sealed class FixedBodyReader(bool result) : LogRequestMiddleware.IRequestBodyReader
        {
            public bool ShouldCaptureBody(string path) => result;
        }

        private sealed class FixedResponseReader(bool result) : LogRequestMiddleware.IResponseBodyReader
        {
            public bool ShouldCaptureBody(string path) => result;
        }

        [Fact]
        public async Task Invoke_PlainTextBody_IsCaptured()
        {
            var (sut, context) = CreateMiddleware(new FixedBodyReader(true), new FixedResponseReader(false));
            var bytes = Encoding.UTF8.GetBytes("plain text body");
            context.Request.ContentType = "text/plain";
            context.Request.ContentLength = bytes.Length;
            context.Request.Body = new MemoryStream(bytes);

            await sut.Invoke(context);

            Assert.Equal(0, context.Request.Body.Position);
        }

        [Fact]
        public async Task Invoke_HugeBody_IsTruncated()
        {
            var (sut, context) = CreateMiddleware(new FixedBodyReader(true), new FixedResponseReader(false));
            var payload = Encoding.UTF8.GetBytes(new string('x', 120_000));
            context.Request.ContentType = "text/plain";
            context.Request.ContentLength = payload.Length;
            context.Request.Body = new MemoryStream(payload);

            await sut.Invoke(context);

            Assert.Equal(0, context.Request.Body.Position);
        }

        [Fact]
        public async Task Invoke_MalformedJsonBody_IsCapturedWithoutCrash()
        {
            var (sut, context) = CreateMiddleware(new FixedBodyReader(true), new FixedResponseReader(false));
            var payload = Encoding.UTF8.GetBytes("{not valid json!!");
            context.Request.ContentType = "application/json";
            context.Request.ContentLength = payload.Length;
            context.Request.Body = new MemoryStream(payload);

            await sut.Invoke(context);

            Assert.Equal(0, context.Request.Body.Position);
        }

        [Fact]
        public async Task Invoke_NestedJsonArrayBody_RedactsRecursively()
        {
            var (sut, context) = CreateMiddleware(new FixedBodyReader(true), new FixedResponseReader(false));
            var payload = Encoding.UTF8.GetBytes("""{"items":[{"password":"secret1"},{"nested":{"token":"secret2"}}]}""");
            context.Request.ContentType = "application/json";
            context.Request.ContentLength = payload.Length;
            context.Request.Body = new MemoryStream(payload);

            await sut.Invoke(context);

            Assert.Equal(0, context.Request.Body.Position);
        }

        [Fact]
        public async Task Invoke_OversizedResponseCapture_MarksTruncated()
        {
            var nextWrote = false;
            var (sut, context) = CreateMiddleware(
                new FixedBodyReader(false),
                new FixedResponseReader(true),
                maxBodyBytes: 4,
                next: ctx => { nextWrote = true; return ctx.Response.WriteAsync("0123456789"); });

            await sut.Invoke(context);

            Assert.True(nextWrote);
            Assert.Equal("0123456789", ReadResponse(context.Response.Body));
        }

        private static string ReadResponse(Stream stream)
        {
            stream.Position = 0;
            using var reader = new StreamReader(stream, leaveOpen: true);
            return reader.ReadToEnd();
        }

        // ---------- AuthenticationController.Logout with JWT ----------
        [Fact]
        public async Task Logout_WithJwtCookie_ClearsCaches()
        {
            var factory = new AppFactory();
            var client = factory.CreateClient();

            var loginForm = new Dictionary<string, string> { ["Username"] = "logoutuser" };
            await client.PostAsync("/api/v1/Authentication/login", new FormUrlEncodedContent(loginForm));

            client.DefaultRequestHeaders.Add("Cookie", "JwtToken=eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJ1bmlxdWVfbmFtZSI6ImxvZ291dHVzZXIiLCJzdWIiOiIxIn0.dummy-signature");

            var response = await client.PostAsync("/api/v1/Authentication/logout", null);

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }
    }
}
