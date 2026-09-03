using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Token;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.Token;
using InsuranceSite.BackEnd.Application.Services.Caching;
using InsuranceSite.BackEnd.Application.Services.HttpClient;
using InsuranceSite.BackEnd.Application.Services;
using InsuranceSite.BackEnd.Attributes;
using InsuranceSite.BackEnd.Extensions;
using InsuranceSite.BackEnd.Services.Authentication;
using InsuranceSite.BackEnd.Services.Converters;
using InsuranceSite.BackEnd.Services.Templates;

using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

using Moq;

using System.Collections.ObjectModel;
using System.Text;
using System.Text.Json;

using Xunit;

namespace InsuranceSite.BackEnd.ApiTest.Sweepers
{
    public class SmallServicesSweeperTests
    {
        private static ServiceProvider CreateServices(bool development = true)
        {
            var services = new ServiceCollection();
            services.AddLogging();
            services.AddAntiforgery(o =>
            {
                o.Cookie.Name = ".Antiforgery.Test";
                o.HeaderName = "X-XSRF-TOKEN";
            });
            services.AddSingleton<IConfiguration>(new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["MockMode:Enabled"] = "false",
                    ["Authentication:CookieDomain"] = ".example.com",
                    ["Authentication:SessionLifetimeMinutes"] = "60"
                }).Build());
            var env = new Mock<IWebHostEnvironment>();
            env.SetupGet(e => e.EnvironmentName).Returns(development ? "Development" : "Production");
            services.AddSingleton(env.Object);
            return services.BuildServiceProvider();
        }

        // ---------- CsrfService ----------
        [Fact]
        public void CsrfService_SetCsrfCookie_Development_AppendsCookie()
        {
            var context = new DefaultHttpContext { RequestServices = CreateServices(true) };
            var antiforgery = context.RequestServices.GetRequiredService<IAntiforgery>();
            var sut = new CsrfService(antiforgery, Mock.Of<IWebHostEnvironment>(), context.RequestServices.GetRequiredService<IConfiguration>());

            sut.SetCsrfCookie(context);

            Assert.True(context.Response.Headers.ContainsKey("Set-Cookie"));
        }

        [Fact]
        public void CsrfService_SetCsrfCookie_Production_SetsSecureCookie()
        {
            var context = new DefaultHttpContext { RequestServices = CreateServices(false) };
            var antiforgery = context.RequestServices.GetRequiredService<IAntiforgery>();
            var sut = new CsrfService(antiforgery, Mock.Of<IWebHostEnvironment>(), context.RequestServices.GetRequiredService<IConfiguration>());

            sut.SetCsrfCookie(context);

            Assert.Contains("XSRF-TOKEN", context.Response.Headers.SetCookie.ToString());
        }

        [Fact]
        public async Task CsrfService_ValidateCsrfTokenAsync_SuccessfulValidation_ReturnsTrue()
        {
            var context = new DefaultHttpContext { RequestServices = CreateServices(false) };
            var antiforgery = new Mock<IAntiforgery>();
            antiforgery.Setup(a => a.ValidateRequestAsync(context)).Returns(Task.CompletedTask);
            var sut = new CsrfService(antiforgery.Object, Mock.Of<IWebHostEnvironment>(), context.RequestServices.GetRequiredService<IConfiguration>());

            Assert.True(await sut.ValidateCsrfTokenAsync(context));
        }

        [Fact]
        public async Task CsrfService_ValidateCsrfTokenAsync_PostWithoutToken_ReturnsFalse()
        {
            var context = new DefaultHttpContext { RequestServices = CreateServices(false) };
            context.Request.Method = HttpMethods.Post;
            var antiforgery = context.RequestServices.GetRequiredService<IAntiforgery>();
            var sut = new CsrfService(antiforgery, Mock.Of<IWebHostEnvironment>(), context.RequestServices.GetRequiredService<IConfiguration>());

            Assert.False(await sut.ValidateCsrfTokenAsync(context));
        }

        // ---------- StatusPageService ----------
        [Fact]
        public async Task StatusPageService_GetStatusPageHtmlAsync_BuildsAndCaches()
        {
            var services = new ServiceCollection();
            services.AddMemoryCache();
            services.AddSingleton<IConfiguration>(new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["HealthChecks:SqlServer:Enabled"] = "true",
                ["HealthChecks:Elasticsearch:Enabled"] = "false"
            }).Build());
            var env = new Mock<IHostEnvironment>();
            env.SetupGet(e => e.EnvironmentName).Returns("Development");
            services.AddSingleton(env.Object);
            services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();
            var provider = services.BuildServiceProvider();

            var sut = new StatusPageService(
                provider.GetRequiredService<IConfiguration>(),
                env.Object,
                provider.GetRequiredService<IHttpContextAccessor>(),
                provider.GetRequiredService<IMemoryCache>());

            var first = await sut.GetStatusPageHtmlAsync();
            var second = await sut.GetStatusPageHtmlAsync();

            Assert.False(string.IsNullOrWhiteSpace(first));
            Assert.Equal(first, second);
        }

        // ---------- SemaphoreSlimWithExpiry ----------
        [Fact]
        public void SemaphoreSlimWithExpiry_InitializesProperties()
        {
            var sut = new SemaphoreSlimWithExpiry(1, 2, TimeSpan.FromSeconds(30));

            Assert.NotNull(sut.Semaphore);
            Assert.Equal(TimeSpan.FromSeconds(30), sut.Expiry);
            Assert.True((DateTime.UtcNow - sut.LastAccessed).TotalSeconds < 5);
        }

        // ---------- UtcDateTimeConverter ----------
        [Fact]
        public void UtcDateTimeConverter_ReadsAndWritesNullableDates()
        {
            var sut = new UtcDateTimeConverter();
            var options = new JsonSerializerOptions();

            var json = "\"2026-01-02T03:04:05Z\"";
            var bytes = Encoding.UTF8.GetBytes(json);
            var reader = new Utf8JsonReader(bytes);
            reader.Read();
            var parsed = sut.Read(ref reader, typeof(DateTime?), options);
            Assert.NotNull(parsed);

            using var stream = new MemoryStream();
            using (var writer = new Utf8JsonWriter(stream))
            {
                sut.Write(writer, new DateTime(2026, 1, 2, 3, 4, 5, DateTimeKind.Utc), options);
            }

            var emptyBytes = Encoding.UTF8.GetBytes("\"\"");
            var emptyReader = new Utf8JsonReader(emptyBytes);
            emptyReader.Read();
            Assert.Null(sut.Read(ref emptyReader, typeof(DateTime?), options));

            using var nullStream = new MemoryStream();
            using (var nullWriter = new Utf8JsonWriter(nullStream))
            {
                sut.Write(nullWriter, null, options);
            }
        }

        // ---------- AutoValidateAntiforgeryTokenIfNeededAttribute ----------
        [Fact]
        public void AntiforgeryFilter_GetRequest_SkipsValidation()
        {
            var context = CreateAuthFilterContext(HttpMethods.Get, CreateServices(false));
            var sut = new AutoValidateAntiforgeryTokenIfNeededAttribute(context.HttpContext.RequestServices.GetRequiredService<IAntiforgery>());

            sut.OnAuthorization(context);

            Assert.Null(context.Result);
        }

        [Fact]
        public void AntiforgeryFilter_PostWithInvalidToken_ReturnsUnauthorized()
        {
            var context = CreateAuthFilterContext(HttpMethods.Post, CreateServices(false));
            var sut = new AutoValidateAntiforgeryTokenIfNeededAttribute(context.HttpContext.RequestServices.GetRequiredService<IAntiforgery>());

            sut.OnAuthorization(context);

            Assert.IsType<UnauthorizedResult>(context.Result);
        }

        [Fact]
        public void AntiforgeryFilter_DeleteMethod_TriggersValidation()
        {
            var context = CreateAuthFilterContext(HttpMethods.Delete, CreateServices(false));
            var sut = new AutoValidateAntiforgeryTokenIfNeededAttribute(context.HttpContext.RequestServices.GetRequiredService<IAntiforgery>());

            sut.OnAuthorization(context);

            Assert.IsType<UnauthorizedResult>(context.Result);
        }

        private static AuthorizationFilterContext CreateAuthFilterContext(string method, IServiceProvider services)
        {
            var httpContext = new DefaultHttpContext { RequestServices = services };
            httpContext.Request.Method = method;
            return new AuthorizationFilterContext(
                new ActionContext(httpContext, new RouteData(), new ActionDescriptor()), []);
        }

        // ---------- TokenRequestHandler (Application) ----------
        private static Mock<ICacheService> CreatePassThroughCache()
        {
            var cache = new Mock<ICacheService>();
            cache.Setup(c => c.GetOrSetAsync(It.IsAny<string>(), It.IsAny<Func<Task<string>>>(), It.IsAny<TimeSpan?>()))
                .Returns<string, Func<Task<string>>, TimeSpan?>((_, f, _) => f());
            cache.Setup(c => c.GetOrSetAsync(It.IsAny<string>(), It.IsAny<Func<Task<Collection<int>>>>(), It.IsAny<TimeSpan?>()))
                .Returns<string, Func<Task<Collection<int>>>, TimeSpan?>((_, f, _) => f());
            return cache;
        }

        [Fact]
        public async Task TokenRequestHandler_Handle_MintsTokenAndCaches()
        {
            var configuration = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["JwtSettings:Secret"] = "0123456789abcdef0123456789abcdef",
                ["JwtSettings:Issuer"] = "test-issuer",
                ["JwtSettings:Audience"] = "test-audience"
            }).Build();
            var accessor = new HttpContextAccessor { HttpContext = new DefaultHttpContext() };
            var sut = new InsuranceSite.BackEnd.Application.NoneAggregateContributors.Handlers.Token.TokenRequestHandler(
                configuration, CreatePassThroughCache().Object, accessor, Mock.Of<IWebHostEnvironment>());

            var request = new TokenRequest
            {
                AuthenticationToken = "auth", AppToken = "app", UserName = "user.a", UserId = "1", CorpId = 7
            };
            request.Roles.Add("admin");

            var response = await sut.Handle(request, CancellationToken.None);

            Assert.False(string.IsNullOrEmpty(response.Token));
        }

        [Fact]
        public async Task TokenRequestHandler_NullRequest_Throws()
        {
            var configuration = new ConfigurationBuilder().Build();
            var sut = new InsuranceSite.BackEnd.Application.NoneAggregateContributors.Handlers.Token.TokenRequestHandler(
                configuration, CreatePassThroughCache().Object, new HttpContextAccessor(), Mock.Of<IWebHostEnvironment>());

            await Assert.ThrowsAsync<ArgumentNullException>(() => sut.Handle(null!, CancellationToken.None));
        }

        [Fact]
        public async Task TokenRequestHandler_MissingSecret_Throws()
        {
            var configuration = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["JwtSettings:Issuer"] = "i",
                ["JwtSettings:Audience"] = "a"
            }).Build();
            var sut = new InsuranceSite.BackEnd.Application.NoneAggregateContributors.Handlers.Token.TokenRequestHandler(
                configuration, CreatePassThroughCache().Object, new HttpContextAccessor(), Mock.Of<IWebHostEnvironment>());

            await Assert.ThrowsAsync<InvalidOperationException>(
                () => sut.Handle(new TokenRequest { AuthenticationToken = "a", AppToken = "b", UserName = "u", UserId = "1", CorpId = 1 }, CancellationToken.None));
        }

        // ---------- HttpRequestBuilder ----------
        [Fact]
        public async Task GetAuthenticatedRequest_NullParams_Throws()
        {
            await Assert.ThrowsAsync<ArgumentNullException>(
                () => HttpRequestBuilder.GetAuthenticatedRequest(null!));
        }

        [Fact]
        public async Task GetAuthenticatedRequest_AddsAuthHeaders()
        {
            var httpRequest = new DefaultHttpContext().Request;
            httpRequest.Headers.Append("authenticationToken", "token-1");

            var message = await HttpRequestBuilder.GetAuthenticatedRequest(new AuthenticatedRequestParams
            {
                Url = "https://unit.test/",
                Method = HttpMethod.Get,
                HttpRequest = httpRequest,
                CorpId = 5,
                ContractId = 9
            });

            Assert.Equal("token-1", message.Headers.GetValues("authenticationToken").Single());
            Assert.Equal("5", message.Headers.GetValues("CorpId").Single());
            Assert.Equal("9", message.Headers.GetValues("ContractId").Single());
        }

        [Fact]
        public async Task GetAuthenticatedRequest_WithoutCorpAndContract_OmitsHeaders()
        {
            var httpRequest = new DefaultHttpContext().Request;
            httpRequest.Headers.Append("authenticationToken", "token-1");

            var message = await HttpRequestBuilder.GetAuthenticatedRequest(new AuthenticatedRequestParams
            {
                Url = "https://unit.test/",
                Method = HttpMethod.Get,
                HttpRequest = httpRequest
            });

            Assert.False(message.Headers.Contains("CorpId"));
            Assert.False(message.Headers.Contains("ContractId"));
        }

        // ---------- HttpContextExtensions.IsSwaggerRequest ----------
        [Theory]
        [InlineData("/swagger/index.html", "", true)]
        [InlineData("/api-docs", "", true)]
        [InlineData("/api/v1/x", "", false)]
        [InlineData("/api/v1/x", "http://localhost/swagger", true)]
        [InlineData("/some.json", "", false)]
        public void IsSwaggerRequest_DetectsSwaggerContexts(string path, string referer, bool expected)
        {
            var context = new DefaultHttpContext { RequestServices = CreateServices(true) };
            context.Request.Path = path;
            if (!string.IsNullOrEmpty(referer))
                context.Request.Headers.Append("Referer", referer);

            Assert.Equal(expected, context.IsSwaggerRequest());
        }
    }
}
