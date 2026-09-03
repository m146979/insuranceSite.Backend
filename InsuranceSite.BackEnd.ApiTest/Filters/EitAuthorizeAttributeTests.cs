using MediatR;
using MapsterMapper;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Moq;

using InsuranceSite.BackEnd.Filters;
using InsuranceSite.BackEnd.Services.Authentication;

using Xunit;

namespace InsuranceSite.BackEnd.ApiTest.Filters
{
    public class EitAuthorizeAttributeTests
    {
        private readonly Mock<ITokenService> _tokenService = new();

        private AuthorizationFilterContext CreateContext(bool allowAnonymous = false, bool development = true, string? mockMode = null, string? jwtCookie = null)
        {
            var httpContext = new DefaultHttpContext();

            var services = new ServiceCollection();
            services.AddSingleton(_tokenService.Object);
            services.AddSingleton<IConfiguration>(new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?> { ["MockMode:Enabled"] = mockMode })
                .Build());
            var env = new Mock<IWebHostEnvironment>();
            env.SetupGet(e => e.EnvironmentName).Returns(development ? "Development" : "Production");
            services.AddSingleton(env.Object);
            httpContext.RequestServices = services.BuildServiceProvider();

            if (jwtCookie != null)
                httpContext.Request.Headers.Cookie = jwtCookie;

            var actionDescriptor = new ActionDescriptor();
            if (allowAnonymous)
                actionDescriptor.EndpointMetadata = [new Microsoft.AspNetCore.Authorization.AllowAnonymousAttribute()];

            return new AuthorizationFilterContext(
                new ActionContext(httpContext, new RouteData(), actionDescriptor),
                []);
        }

        [Fact]
        public async Task OnAuthorization_AllowAnonymousMetadata_Passes()
        {
            var attribute = new EitAuthorizeAttribute();
            var context = CreateContext(allowAnonymous: true);

            await attribute.OnAuthorizationAsync(context);

            Assert.Null(context.Result);
        }

        [Fact]
        public async Task OnAuthorization_MockModeDevelopment_Passes()
        {
            var attribute = new EitAuthorizeAttribute();
            var context = CreateContext(mockMode: "true");

            await attribute.OnAuthorizationAsync(context);

            Assert.Null(context.Result);
        }

        [Fact]
        public async Task OnAuthorization_NoJwtCookie_ReturnsUnauthorized()
        {
            var attribute = new EitAuthorizeAttribute();
            var context = CreateContext(development: false, mockMode: "false");

            await attribute.OnAuthorizationAsync(context);

            Assert.IsType<UnauthorizedObjectResult>(context.Result);
        }

        [Fact]
        public async Task OnAuthorization_InvalidToken_ReturnsUnauthorized()
        {
            _tokenService.Setup(t => t.ValidateTokenAsync(It.IsAny<string>()))
                .ReturnsAsync((false, (string?)null));
            var attribute = new EitAuthorizeAttribute();
            var context = CreateContext(development: false, mockMode: "false", jwtCookie: "JwtToken=invalid");

            await attribute.OnAuthorizationAsync(context);

            Assert.IsType<UnauthorizedObjectResult>(context.Result);
        }

        [Fact]
        public async Task OnAuthorization_ValidToken_Passes()
        {
            _tokenService.Setup(t => t.ValidateTokenAsync(It.IsAny<string>()))
                .ReturnsAsync((true, (string?)"user.a"));
            var attribute = new EitAuthorizeAttribute();
            var context = CreateContext(development: false, mockMode: "false", jwtCookie: "JwtToken=valid");

            await attribute.OnAuthorizationAsync(context);

            Assert.Null(context.Result);
        }
    }
}
