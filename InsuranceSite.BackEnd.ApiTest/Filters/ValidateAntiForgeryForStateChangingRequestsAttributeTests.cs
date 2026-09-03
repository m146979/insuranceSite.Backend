using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Routing;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Moq;

using Xunit;

using InsuranceSite.BackEnd.Filters;

namespace InsuranceSite.BackEnd.ApiTest.Filters
{
    public class ValidateAntiForgeryForStateChangingRequestsAttributeTests
    {
        private static DefaultHttpContext CreateHttpContext(bool development = false, bool mockMode = false)
        {
            var httpContext = new DefaultHttpContext();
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
            httpContext.RequestServices = services.BuildServiceProvider();
            return httpContext;
        }

        private static AuthorizationFilterContext CreateContext(bool development = false, bool mockMode = false, bool ignoreTokenMetadata = false, string method = "GET")
        {
            var httpContext = CreateHttpContext(development, mockMode);

            var metadata = new List<object>();
            if (ignoreTokenMetadata)
                metadata.Add(new IgnoreAntiforgeryTokenAttribute());
            var endpoint = new Endpoint(
                httpContext => Task.CompletedTask,
                new EndpointMetadataCollection(metadata),
                "test-endpoint");
            httpContext.SetEndpoint(endpoint);
            httpContext.Request.Method = method;

            return new AuthorizationFilterContext(
                new ActionContext(httpContext, new RouteData(), new Microsoft.AspNetCore.Mvc.Abstractions.ActionDescriptor()),
                []);
        }

        [Fact]
        public async Task OnAuthorization_GetRequest_PassesWithoutValidation()
        {
            var attribute = new ValidateAntiForgeryForStateChangingRequestsAttribute();
            var context = CreateContext(method: "GET");

            await attribute.OnAuthorizationAsync(context);

            Assert.Null(context.Result);
        }

        [Fact]
        public async Task OnAuthorization_MockModeSkipsValidation()
        {
            var attribute = new ValidateAntiForgeryForStateChangingRequestsAttribute();
            var context = CreateContext(development: true, mockMode: true, method: "POST");

            await attribute.OnAuthorizationAsync(context);

            Assert.Null(context.Result);
        }

        [Fact]
        public async Task OnAuthorization_PostWithIgnoreAntiforgeryToken_Passes()
        {
            var attribute = new ValidateAntiForgeryForStateChangingRequestsAttribute();
            var context = CreateContext(ignoreTokenMetadata: true, method: "POST");

            await attribute.OnAuthorizationAsync(context);

            Assert.Null(context.Result);
        }

        [Fact]
        public async Task OnAuthorization_PostWithInvalidToken_ReturnsBadRequest()
        {
            var attribute = new ValidateAntiForgeryForStateChangingRequestsAttribute();
            var context = CreateContext(method: "DELETE");

            await attribute.OnAuthorizationAsync(context);

            Assert.IsType<BadRequestObjectResult>(context.Result);
        }
    }
}
