using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Moq;

using Xunit;

using InsuranceSite.BackEnd.WebAPI.Middlewares;

namespace InsuranceSite.BackEnd.ApiTest.Middlewares
{
    public class CsrfTokenMiddlewareTests
    {
        private static ServiceProvider CreateServices(bool development = true, bool mockMode = false)
        {
            var services = new ServiceCollection();
            services.AddLogging();
            services.AddAntiforgery(o =>
            {
                o.Cookie.Name = ".Antiforgery.Test";
                o.HeaderName = "X-XSRF-TOKEN";
            });
            services.AddSingleton<IConfiguration>(new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?> { ["MockMode:Enabled"] = mockMode ? "true" : "false" })
                .Build());
            var env = new Mock<IWebHostEnvironment>();
            env.SetupGet(e => e.EnvironmentName).Returns(development ? "Development" : "Production");
            services.AddSingleton(env.Object);
            return services.BuildServiceProvider();
        }

        private static CsrfTokenMiddleware CreateMiddleware(IAntiforgery antiforgery) =>
            new(
                _ => Task.CompletedTask,
                antiforgery,
                Mock.Of<IWebHostEnvironment>(),
                new ConfigurationBuilder().Build(),
                Microsoft.Extensions.Logging.Abstractions.NullLogger<CsrfTokenMiddleware>.Instance);

        private static DefaultHttpContext CreateContext(bool development, bool mockMode)
        {
            var httpContext = new DefaultHttpContext
            {
                RequestServices = CreateServices(development, mockMode)
            };
            return httpContext;
        }

        [Fact]
        public async Task Invoke_GetNonApiPath_IssuesCsrfCookie()
        {
            var context = CreateContext(development: true, mockMode: false);
            context.Request.Method = HttpMethods.Get;
            context.Request.Path = "/some-page";
            var antiforgery = context.RequestServices.GetRequiredService<IAntiforgery>();

            await CreateMiddleware(antiforgery).InvokeAsync(context);

            Assert.True(context.Response.Headers.ContainsKey("Set-Cookie"));
            var cookie = context.Response.Headers.SetCookie.ToString();
            Assert.Contains("XSRF-TOKEN=", cookie);
        }

        [Fact]
        public async Task Invoke_GetApiPath_DoesNotIssueCookie()
        {
            var context = CreateContext(development: true, mockMode: false);
            context.Request.Method = HttpMethods.Get;
            context.Request.Path = "/api/v1/products";

            await CreateMiddleware(context.RequestServices.GetRequiredService<IAntiforgery>()).InvokeAsync(context);

            Assert.False(context.Response.Headers.ContainsKey("Set-Cookie"));
        }

        [Fact]
        public async Task Invoke_PostRequest_DoesNotIssueCookie()
        {
            var context = CreateContext(development: true, mockMode: false);
            context.Request.Method = HttpMethods.Post;
            context.Request.Path = "/some-page";

            await CreateMiddleware(context.RequestServices.GetRequiredService<IAntiforgery>()).InvokeAsync(context);

            Assert.False(context.Response.Headers.ContainsKey("Set-Cookie"));
        }

        [Fact]
        public async Task Invoke_MockModeSkipsValidation_DoesNotIssueCookie()
        {
            var context = CreateContext(development: true, mockMode: true);
            context.Request.Method = HttpMethods.Get;
            context.Request.Path = "/some-page";

            await CreateMiddleware(context.RequestServices.GetRequiredService<IAntiforgery>()).InvokeAsync(context);

            Assert.False(context.Response.Headers.ContainsKey("Set-Cookie"));
        }

        [Fact]
        public async Task Invoke_NullContext_Throws()
        {
            var context = CreateContext(development: true, mockMode: false);
            var middleware = CreateMiddleware(context.RequestServices.GetRequiredService<IAntiforgery>());
            await Assert.ThrowsAsync<ArgumentNullException>(() => middleware.InvokeAsync(null!));
        }
    }
}
