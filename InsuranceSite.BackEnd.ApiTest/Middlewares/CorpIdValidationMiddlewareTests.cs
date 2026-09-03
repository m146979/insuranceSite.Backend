using InsuranceSite.BackEnd.Middlewares;
using InsuranceSite.BackEnd.Services;

using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

using FluentValidation.Results;

using Moq;

using System.Text;

using Xunit;

namespace InsuranceSite.BackEnd.ApiTest.Middlewares
{
    public class CorpIdValidationMiddlewareTests
    {
        // Manual fake: the interface is internal, so Moq cannot proxy it without
        // InternalsVisibleTo("DynamicProxyGenAssembly2").
        private sealed class FakeCorpIdValidationService : ICorpIdValidationService
        {
            public Func<string, string, string, ValidationResult> OnGetValidationResult { get; set; } =
                (_, _, _) => new ValidationResult();

            public Exception? OnCall { get; set; }

            public Task<bool> ValidateAsync(string jwtCorpId, string parameterCorpId, string parameterName = "corpId") =>
                throw new NotSupportedException();

            public Task<ValidationResult> GetValidationResultAsync(string jwtCorpId, string parameterCorpId, string parameterName = "corpId")
            {
                if (OnCall != null)
                    return Task.FromException<ValidationResult>(OnCall);

                return Task.FromResult(OnGetValidationResult(jwtCorpId, parameterCorpId, parameterName));
            }
        }

        private readonly FakeCorpIdValidationService _validationService = new();

        private CorpIdValidationMiddleware CreateMiddleware(string jwtCorpId = "7") =>
            new(
                CreateAuthHeaders(jwtCorpId),
                _validationService);

        private static InsuranceSite.BackEnd.Application.Services.Authentication.Interfaces.IAuthHeadersAccessor CreateAuthHeaders(string corpId)
        {
            var accessor = new Mock<InsuranceSite.BackEnd.Application.Services.Authentication.Interfaces.IAuthHeadersAccessor>();
            accessor.Setup(a => a.GetCorpId()).Returns(corpId);
            return accessor.Object;
        }

        private static DefaultHttpContext CreateContext(Action<HttpContext>? configure = null)
        {
            var context = new DefaultHttpContext { RequestServices = CreateServicesStatic() };
            context.Response.Body = new MemoryStream();
            configure?.Invoke(context);
            return context;
        }

        private static ServiceProvider CreateServicesStatic()
        {
            var services = new ServiceCollection();
            services.AddLogging();
            services.AddSingleton<IConfiguration>(new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?> { ["MockMode:Enabled"] = "false" })
                .Build());
            var env = new Mock<IWebHostEnvironment>();
            env.SetupGet(e => e.EnvironmentName).Returns("Development");
            services.AddSingleton(env.Object);
            return services.BuildServiceProvider();
        }

        private static Task Next(HttpContext context) => context.Response.WriteAsync("next-ok");

        [Fact]
        public async Task HealthAndStatusPaths_SkipValidation()
        {
            foreach (var path in new[] { "/health", "/health/ready", "/status" })
            {
                var context = new DefaultHttpContext { RequestServices = CreateServicesStatic() };
                context.Request.Path = path;
                var nextCalled = false;

                await CreateMiddleware().InvokeAsync(context, ctx => { nextCalled = true; return Next(ctx); });

                Assert.True(nextCalled, $"Path {path} should skip validation");
            }
        }

        [Fact]
        public async Task NoJwtCorpId_SkipsValidation()
        {
            var context = CreateContext();
            context.Request.Path = "/api/v1/test";
            var nextCalled = false;

            await CreateMiddleware(jwtCorpId: "").InvokeAsync(context, ctx => { nextCalled = true; return Next(ctx); });

            Assert.True(nextCalled);
        }

        [Fact]
        public async Task QueryCorpId_Matches_PassesThrough()
        {
            var context = CreateContext();
            context.Request.Path = "/api/v1/test";
            context.Request.Query = new QueryCollection(new Dictionary<string, Microsoft.Extensions.Primitives.StringValues>
            {
                ["corpId"] = "7"
            });
            _validationService.OnGetValidationResult = (_, _, _) => new ValidationResult();
            var nextCalled = false;

            await CreateMiddleware().InvokeAsync(context, ctx => { nextCalled = true; return Next(ctx); });

            Assert.True(nextCalled);
        }

        [Fact]
        public async Task QueryCorpId_Mismatch_Returns403Problem()
        {
            var context = CreateContext();
            context.Request.Path = "/api/v1/test";
            context.Request.Query = new QueryCollection(new Dictionary<string, Microsoft.Extensions.Primitives.StringValues>
            {
                ["corpId"] = "9"
            });
            _validationService.OnGetValidationResult =
                (_, _, _) => new ValidationResult(new[] { new FluentValidation.Results.ValidationFailure("corpId", "mismatch") });

            await CreateMiddleware().InvokeAsync(context, Next);

            Assert.Equal(StatusCodes.Status403Forbidden, context.Response.StatusCode);
        }

        [Fact]
        public async Task PostJsonBody_ObjectCorpId_Mismatch_Returns403()
        {
            var context = CreateContext();
            context.Request.Path = "/api/v1/test";
            context.Request.Method = HttpMethods.Post;
            context.Request.ContentType = "application/json";
            context.Request.ContentLength = 16;
            var payload = Encoding.UTF8.GetBytes("""{"corpId":9,"x":1}""");
            context.Request.Body = new MemoryStream(payload);
            context.Request.ContentLength = payload.Length;
            _validationService.OnGetValidationResult =
                (_, _, _) => new ValidationResult(new[] { new ValidationFailure("corpId", "mismatch") });

            await CreateMiddleware().InvokeAsync(context, Next);

            Assert.Equal(StatusCodes.Status403Forbidden, context.Response.StatusCode);
        }

        [Fact]
        public async Task PostJsonBody_ObjectCorpId_Matches_PassesThrough()
        {
            var context = CreateContext();
            context.Request.Path = "/api/v1/test";
            context.Request.Method = HttpMethods.Post;
            context.Request.ContentType = "application/json";
            var payload = Encoding.UTF8.GetBytes("""{"corpId":7}""");
            context.Request.Body = new MemoryStream(payload);
            context.Request.ContentLength = payload.Length;
            _validationService.OnGetValidationResult = (_, _, _) => new ValidationResult();
            var nextCalled = false;

            await CreateMiddleware().InvokeAsync(context, ctx => { nextCalled = true; return Next(ctx); });

            Assert.True(nextCalled);
        }

        [Fact]
        public async Task PostJsonBody_ArrayItems_AreValidated()
        {
            var context = CreateContext();
            context.Request.Path = "/api/v1/test";
            context.Request.Method = HttpMethods.Post;
            context.Request.ContentType = "application/json";
            var payload = Encoding.UTF8.GetBytes("""[{"name":"a"},{"corpId":"9"}]""");
            context.Request.Body = new MemoryStream(payload);
            context.Request.ContentLength = payload.Length;
            _validationService.OnGetValidationResult =
                (_, _, _) => new ValidationResult(new[] { new ValidationFailure("corpId", "mismatch") });

            await CreateMiddleware().InvokeAsync(context, Next);

            Assert.Equal(StatusCodes.Status403Forbidden, context.Response.StatusCode);
        }

        [Fact]
        public async Task PostInvalidJson_Returns400()
        {
            var context = CreateContext();
            context.Request.Path = "/api/v1/test";
            context.Request.Method = HttpMethods.Post;
            context.Request.ContentType = "application/json";
            var payload = Encoding.UTF8.GetBytes("{invalid");
            context.Request.Body = new MemoryStream(payload);
            context.Request.ContentLength = payload.Length;

            await CreateMiddleware().InvokeAsync(context, Next);

            Assert.Equal(StatusCodes.Status400BadRequest, context.Response.StatusCode);
        }

        [Fact]
        public async Task PostNonJsonContentType_SkipsBodyValidation()
        {
            var context = CreateContext();
            context.Request.Path = "/api/v1/test";
            context.Request.Method = HttpMethods.Post;
            context.Request.ContentType = "application/octet-stream";
            var nextCalled = false;

            await CreateMiddleware().InvokeAsync(context, ctx => { nextCalled = true; return Next(ctx); });

            Assert.True(nextCalled);
        }

        [Fact]
        public async Task GetRequest_SkipsBodyValidation()
        {
            var context = CreateContext();
            context.Request.Path = "/api/v1/test";
            context.Request.Method = HttpMethods.Get;
            var nextCalled = false;

            await CreateMiddleware().InvokeAsync(context, ctx => { nextCalled = true; return Next(ctx); });

            Assert.True(nextCalled);
        }

        [Fact]
        public async Task ValidationServiceThrowsGeneric_Returns500()
        {
            var context = CreateContext();
            context.Request.Path = "/api/v1/test";
            context.Request.Query = new QueryCollection(new Dictionary<string, Microsoft.Extensions.Primitives.StringValues>
            {
                ["corpId"] = "9"
            });
            _validationService.OnCall = new InvalidOperationException("boom");

            await CreateMiddleware().InvokeAsync(context, Next);

            Assert.Equal(StatusCodes.Status500InternalServerError, context.Response.StatusCode);
        }

        [Fact]
        public async Task OperationCanceledException_IsSwallowed()
        {
            var context = CreateContext();
            context.Request.Path = "/api/v1/test";
            context.Request.Query = new QueryCollection(new Dictionary<string, Microsoft.Extensions.Primitives.StringValues>
            {
                ["corpId"] = "9"
            });
            _validationService.OnCall = new OperationCanceledException();

            await CreateMiddleware().InvokeAsync(context, Next);

            Assert.Equal(StatusCodes.Status200OK, context.Response.StatusCode);
        }

        [Fact]
        public async Task MockModeDevelopment_SkipsValidation()
        {
            var services = new ServiceCollection();
            services.AddLogging();
            services.AddSingleton<IConfiguration>(new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?> { ["MockMode:Enabled"] = "true" })
                .Build());
            var env = new Mock<IWebHostEnvironment>();
            env.SetupGet(e => e.EnvironmentName).Returns("Development");
            services.AddSingleton(env.Object);

            var context = new DefaultHttpContext { RequestServices = services.BuildServiceProvider() };
            context.Request.Path = "/api/v1/test";
            var nextCalled = false;

            await CreateMiddleware().InvokeAsync(context, ctx => { nextCalled = true; return Next(ctx); });

            Assert.True(nextCalled);
        }
    }
}
