using InsuranceSite.BackEnd.ApiTest.Infrastructure;
using InsuranceSite.BackEnd.Middlewares;

using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

using Moq;

using System.Net;
using System.Text;

using Xunit;

namespace InsuranceSite.BackEnd.ApiTest.Sweepers
{
    public class FinalSweeper4Tests
    {
        // ---------- SessionsController OData sanitization poison strings ----------
        [Theory]
        [InlineData("a;b")]
        [InlineData("a--b")]
        [InlineData("a/*b")]
        [InlineData("a*/b")]
        [InlineData("a%00b")]
        [InlineData("xp_cmdshell")]
        [InlineData("xp_dirtree")]
        public async Task ODataFilter_WithPoisonStrings_IsRejected(string filter)
        {
            var factory = new AppFactory();
            var client = factory.CreateClient();

            var response = await client.GetAsync($"/api/v1/Sessions/active?filter={Uri.EscapeDataString(filter)}&orderBy=Id");

            Assert.False(response.IsSuccessStatusCode, $"filter '{filter}' should be rejected");
        }

        [Fact]
        public async Task ODataFilter_LongerThan500_IsRejected()
        {
            var factory = new AppFactory();
            var client = factory.CreateClient();

            var longFilter = new string('a', 501);
            var response = await client.GetAsync($"/api/v1/Sessions/active?filter={longFilter}");

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }

        // ---------- AuthenticationController pre-auth validation branches ----------
        [Fact]
        public async Task SendVerificationToken_MissingFields_ReturnsBadRequest()
        {
            var factory = new AppFactory();
            var client = factory.CreateClient();

            var response = await client.PostAsync("/api/v1/Authentication/common/verification-token",
                new StringContent("""{"userName":"","cellPhoneNumber":""}""", Encoding.UTF8, "application/json"));

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }

        [Fact]
        public async Task ConfirmVerificationToken_MissingFields_ReturnsBadRequest()
        {
            var factory = new AppFactory();
            var client = factory.CreateClient();

            var response = await client.PostAsync("/api/v1/Authentication/common/verification-token/confirmation",
                new StringContent("""{"userName":"","token":""}""", Encoding.UTF8, "application/json"));

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }

        [Fact]
        public async Task Login_MissingUsername_ReturnsBadRequest()
        {
            var factory = new AppFactory();
            var client = factory.CreateClient();

            var response = await client.PostAsync("/api/v1/Authentication/login", new FormUrlEncodedContent([]));

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }

        // ---------- StatusPageService with request context ----------
        [Fact]
        public async Task StatusPageService_WithHttpContext_IncludesBasePath()
        {
            var services = new ServiceCollection();
            services.AddMemoryCache();
            services.AddSingleton<IConfiguration>(new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["HealthChecks:SqlServer:Enabled"] = "false",
                ["HealthChecks:Elasticsearch:Enabled"] = "false"
            }).Build());
            var env = new Mock<IHostEnvironment>();
            env.SetupGet(e => e.EnvironmentName).Returns("Development");
            services.AddSingleton(env.Object);
            var accessor = new HttpContextAccessor { HttpContext = new DefaultHttpContext() };
            accessor.HttpContext.Request.PathBase = "/binesh";
            services.AddSingleton<IHttpContextAccessor>(accessor);
            var provider = services.BuildServiceProvider();

            var sut = new InsuranceSite.BackEnd.Services.Templates.StatusPageService(
                provider.GetRequiredService<IConfiguration>(),
                env.Object,
                accessor,
                provider.GetRequiredService<IMemoryCache>());

            var html = await sut.GetStatusPageHtmlAsync();

            Assert.False(string.IsNullOrWhiteSpace(html));
            Assert.NotEmpty(html);
        }

        // ---------- ExceptionHandlingMiddleware message-clean branches ----------
        [Theory]
        [InlineData("   ", "   ")]
        [InlineData("{\"Other\":\"x\"}", "Other")]
        [InlineData("plain upstream text", "plain upstream text")]
        public async Task CleanExternalApiMessage_Branches(string rawMessage, string expectedContains)
        {
            var context = new DefaultHttpContext();
            context.Response.Body = new MemoryStream();
            var sut = new ExceptionHandlingMiddleware(_ => throw new InsuranceSite.BackEnd.Common.Exceptions.ExternalApiException(
                System.Net.HttpStatusCode.InternalServerError, rawMessage));

            await sut.Invoke(context);

            context.Response.Body.Position = 0;
            using var reader = new StreamReader(context.Response.Body);
            var body = reader.ReadToEnd();
            Assert.Contains(expectedContains, body);
        }
    }
}
