using InsuranceSite.BackEnd.Filters;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

using Moq;

using System.Security.Claims;

using Xunit;

namespace InsuranceSite.BackEnd.ApiTest.Filters
{
    public class EitRoleAuthorizeAttributeTests
    {
        private static AuthorizationFilterContext CreateContext(
            ClaimsPrincipal? user,
            bool mockMode = false,
            params object[] metadata)
        {
            var services = new ServiceCollection();
            services.AddLogging();
            services.AddSingleton<IConfiguration>(new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?> { ["MockMode:Enabled"] = mockMode ? "true" : "false" })
                .Build());
            var env = new Mock<IWebHostEnvironment>();
            env.SetupGet(e => e.EnvironmentName).Returns("Development");
            services.AddSingleton(env.Object);

            var httpContext = new DefaultHttpContext { RequestServices = services.BuildServiceProvider() };
            if (user != null)
                httpContext.User = user;

            var actionDescriptor = new ActionDescriptor
            {
                EndpointMetadata = metadata
            };

            return new AuthorizationFilterContext(
                new ActionContext(httpContext, new RouteData(), actionDescriptor),
                []);
        }

        private static ClaimsPrincipal AuthenticatedUser(params string[] roles)
        {
            var identity = new ClaimsIdentity(
                roles.Select(r => new Claim("role", r)), "TestAuth");
            return new ClaimsPrincipal(identity);
        }

        [Fact]
        public void OnAuthorization_NullContext_Throws()
        {
            var attribute = new EitRoleAuthorizeAttribute("Admin");
            Assert.Throws<ArgumentNullException>(() => attribute.OnAuthorization(null!));
        }

        [Fact]
        public void OnAuthorization_AllowAnonymousMetadata_SkipsCheck()
        {
            var context = CreateContext(
                null,
                metadata: new AllowAnonymousAttribute());
            new EitRoleAuthorizeAttribute("Admin").OnAuthorization(context);

            Assert.Null(context.Result);
        }

        [Fact]
        public void OnAuthorization_MockModeDevelopment_SkipsCheck()
        {
            var context = CreateContext(null, mockMode: true);
            new EitRoleAuthorizeAttribute("Admin").OnAuthorization(context);

            Assert.Null(context.Result);
        }

        [Fact]
        public void OnAuthorization_Unauthenticated_Returns401()
        {
            var context = CreateContext(new ClaimsPrincipal());
            new EitRoleAuthorizeAttribute("Admin").OnAuthorization(context);

            Assert.IsType<UnauthorizedObjectResult>(context.Result);
        }

        [Fact]
        public void OnAuthorization_AuthenticatedWithoutRoles_Returns403NoRoles()
        {
            var context = CreateContext(AuthenticatedUser());
            new EitRoleAuthorizeAttribute("Admin").OnAuthorization(context);

            var result = Assert.IsType<ObjectResult>(context.Result);
            Assert.Equal(StatusCodes.Status403Forbidden, result.StatusCode);
        }

        [Fact]
        public void OnAuthorization_RoleMatches_Passes()
        {
            var context = CreateContext(AuthenticatedUser("generaladmin"));
            new EitRoleAuthorizeAttribute("GeneralAdmin").OnAuthorization(context);

            Assert.Null(context.Result);
        }

        [Fact]
        public void OnAuthorization_AnyOfRequiredRoles_Passes()
        {
            var context = CreateContext(AuthenticatedUser("GeneralSupport"));
            new EitRoleAuthorizeAttribute("GeneralAdmin", "GeneralSupport").OnAuthorization(context);

            Assert.Null(context.Result);
        }

        [Fact]
        public void OnAuthorization_EitSupportPrefixTolerance_Passes()
        {
            var context = CreateContext(AuthenticatedUser("eitsupportuser"));
            new EitRoleAuthorizeAttribute("EITSupport").OnAuthorization(context);

            Assert.Null(context.Result);
        }

        [Fact]
        public void OnAuthorization_NoMatchingRole_Returns403Insufficient()
        {
            var context = CreateContext(AuthenticatedUser("GeneralSupport"));
            new EitRoleAuthorizeAttribute("GeneralAdmin").OnAuthorization(context);

            var result = Assert.IsType<ObjectResult>(context.Result);
            Assert.Equal(StatusCodes.Status403Forbidden, result.StatusCode);
        }
    }
}
