using System.Net;
using System.Text;

using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.ActiveProducts;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Authentication.BimegozarCodes;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Health.PreAuth;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Login;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Supervision;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.UserInfo;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.ActiveProducts;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.Authentication.BimegozarCodes;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.Health.PreAuth;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.Login;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.UserInfo;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.BaseInfo.App;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.BaseInfo.App;
using InsuranceSite.BackEnd.Common.Exceptions;
using InsuranceSite.BackEnd.Infrastructure.Handlers.ExternalApiHandlers.ActiveProducts;
using InsuranceSite.BackEnd.Infrastructure.Handlers.ExternalApiHandlers.Authentication.BimegozarCodes;
using InsuranceSite.BackEnd.Infrastructure.Handlers.ExternalApiHandlers.Authentication.Login;
using InsuranceSite.BackEnd.Infrastructure.Handlers.ExternalApiHandlers.BaseInfo.App;
using InsuranceSite.BackEnd.Infrastructure.Handlers.ExternalApiHandlers.EitUsers.UserInfo;
using InsuranceSite.BackEnd.Infrastructure.Handlers.ExternalApiHandlers.Health.PreAuth;
using InsuranceSite.BackEnd.Infrastructure.Handlers.ExternalApiHandlers.Supervision;
using InsuranceSite.BackEnd.Infrastructure.Services.HttpClient;

using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Moq;

using Xunit;

namespace InsuranceSite.BackEnd.InfrastructureTest.Handlers.ExternalApiHandlers
{
    /// <summary>
    /// Covers the thin external-API MediatR handlers (route building, branching,
    /// header handling) against a stubbed upstream.
    /// </summary>
    public sealed class CommonHandlersTests : IDisposable
    {
        private readonly StubHttpMessageHandler _httpStub = new();
        private readonly Mock<IEitHttpClientFactory> _factory = new();

        private readonly IConfiguration _configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ApiManagerUrl"] = "https://unit.test/api",
                ["credentials:app:appname"] = "Sales",
                ["credentials:app:secret"] = "plain-secret"
            })
            .Build();

        public CommonHandlersTests()
        {
            _factory.Setup(f => f.CreateClient(It.IsAny<string>())).Returns(() => new HttpClient(_httpStub));
        }

        private IEitHttpClientFactory Factory => _factory.Object;
        private static IServiceProvider Services => new ServiceCollection().BuildServiceProvider();

        public void Dispose()
        {
            _httpStub.Dispose();
            GC.SuppressFinalize(this);
        }

        private sealed class StubHttpMessageHandler : HttpMessageHandler
        {
            public HttpRequestMessage? LastRequest { get; private set; }
            public HttpResponseMessage Response { get; set; } = new(HttpStatusCode.OK);

            protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
            {
                LastRequest = request;
                return Task.FromResult(Response);
            }
        }

        private static HttpResponseMessage JsonResponse(string json, IEnumerable<KeyValuePair<string, string>>? headers = null) =>
            Build(HttpStatusCode.OK, json, "application/json", headers);

        private static HttpResponseMessage Build(HttpStatusCode status, string body, string mediaType, IEnumerable<KeyValuePair<string, string>>? headers = null)
        {
            var response = new HttpResponseMessage(status)
            {
                Content = new StringContent(body, Encoding.UTF8, mediaType)
            };
            if (headers != null)
            {
                foreach (var (key, value) in headers)
                    response.Headers.TryAddWithoutValidation(key, value);
            }
            return response;
        }

        // --- GetDeveloperCorpsRequestHandler ---

        [Fact]
        public async Task GetDeveloperCorps_ByCorpId_ReturnsSingleItem()
        {
            _httpStub.Response = JsonResponse("""{"Id":5,"Title":"Corp 5"}""");
            var handler = new GetDeveloperCorpsRequestHandler(Factory, _configuration, Services);

            var result = await handler.Handle(new GetDeveloperCorpsRequest { CorpId = 5 }, CancellationToken.None);

            var item = Assert.Single(result);
            Assert.Equal(5, item.Id);
        }

        [Fact]
        public async Task GetDeveloperCorps_WithoutCorpId_ReturnsList()
        {
            _httpStub.Response = JsonResponse("""[{"Id":1},{"Id":2}]""");
            var handler = new GetDeveloperCorpsRequestHandler(Factory, _configuration, Services);

            var result = await handler.Handle(new GetDeveloperCorpsRequest(), CancellationToken.None);

            Assert.Equal(2, result.Count);
        }

        // --- PreAuthCountRequestHandler ---

        [Fact]
        public async Task PreAuthCount_ReturnsList()
        {
            _httpStub.Response = JsonResponse("""[{"Count":3}]""");
            var handler = new PreAuthCountRequestHandler(_configuration, Factory, Services);

            var result = await handler.Handle(new PreAuthCountRequest(), CancellationToken.None);

            Assert.Single(result);
            Assert.Equal(3, result[0].Count);
        }

        [Fact]
        public async Task PreAuthCount_EmptyBody_ReturnsEmptyList()
        {
            _httpStub.Response = Build(HttpStatusCode.OK, string.Empty, "application/json");
            var handler = new PreAuthCountRequestHandler(_configuration, Factory, Services);

            var result = await handler.Handle(new PreAuthCountRequest(), CancellationToken.None);

            Assert.Empty(result);
        }

        // --- ActiveProductsRequestHandler ---

        [Fact]
        public async Task ActiveProducts_WithAppId_BuildsAppRoute()
        {
            _httpStub.Response = JsonResponse("""[{"Id":9,"Name":"App"}]""");
            var handler = new ActiveProductsRequestHandler(Factory, _configuration, Services);

            var result = await handler.Handle(new ActiveProductsRequest { AppId = 9 }, CancellationToken.None);

            Assert.Single(result);
            Assert.Equal(9, result[0].Id);
        }

        [Fact]
        public async Task ActiveProducts_WithoutAppId_BuildsPlainRoute()
        {
            _httpStub.Response = JsonResponse("""[]""");
            var handler = new ActiveProductsRequestHandler(Factory, _configuration, Services);

            var result = await handler.Handle(new ActiveProductsRequest(), CancellationToken.None);

            Assert.Empty(result);
        }

        // --- UserEditRequestHandler ---

        [Fact]
        public async Task UserEdit_ReturnsResponse()
        {
            _httpStub.Response = JsonResponse("""{"UserId":7,"UserName":"user.a"}""");
            var handler = new UserEditRequestHandler(Factory, _configuration, Services);

            var result = await handler.Handle(
                new UserEditRequest { UserName = "user.a" }, CancellationToken.None);

            Assert.Equal("user.a", result.UserName);
        }

        [Fact]
        public async Task UserEdit_EmptyBody_ReturnsDefaultResponse()
        {
            _httpStub.Response = Build(HttpStatusCode.OK, string.Empty, "application/json");
            var handler = new UserEditRequestHandler(Factory, _configuration, Services);

            var result = await handler.Handle(
                new UserEditRequest { UserName = "user.a" }, CancellationToken.None);

            Assert.NotNull(result);
        }

        // --- GetClientAppByIdRequestHandler / GetClientAppRequestHandler ---

        [Fact]
        public async Task GetClientAppById_ReturnsResponse()
        {
            _httpStub.Response = JsonResponse("""{"Id":11,"Name":"App 11"}""");
            var handler = new GetClientAppByIdRequestHandler(Factory, _configuration, Services);

            var result = await handler.Handle(new GetClientAppByIdRequest { ClientAppId = 11 }, CancellationToken.None);

            Assert.Equal(11, result.Id);
        }

        [Fact]
        public async Task GetClientAppById_EmptyBody_ReturnsDefaultResponse()
        {
            _httpStub.Response = Build(HttpStatusCode.OK, string.Empty, "application/json");
            var handler = new GetClientAppByIdRequestHandler(Factory, _configuration, Services);

            var result = await handler.Handle(new GetClientAppByIdRequest { ClientAppId = 11 }, CancellationToken.None);

            Assert.NotNull(result);
        }

        [Fact]
        public async Task GetClientApp_ReturnsResponse()
        {
            _httpStub.Response = JsonResponse("""{"Id":12}""");
            var handler = new GetClientAppRequestHandler(Factory, _configuration, Services);

            var result = await handler.Handle(new GetClientAppRequest { AppId = 12 }, CancellationToken.None);

            Assert.NotNull(result);
        }

        // --- LoginRequestHandler ---

        [Fact]
        public async Task Login_WithAuthenticationTokenHeader_ReturnsResponseWithToken()
        {
            _httpStub.Response = JsonResponse(
                """{"UserName":"user.a"}""",
                [new KeyValuePair<string, string>("authenticationToken", "auth-123")]);
            var handler = new LoginRequestHandler(Factory, _configuration, Services, new HttpContextAccessor());

            var result = await handler.Handle(
                new LoginRequest { Username = "user.a", Password = "secret" }, CancellationToken.None);

            Assert.Equal("auth-123", result.AuthenticationToken);
            Assert.Equal("user.a", result.UserName);
            Assert.Equal("user.a", _httpStub.LastRequest!.Headers.GetValues("username").Single());
        }

        [Fact]
        public async Task Login_NonAsciiPassword_ThrowsBadHttpRequest()
        {
            var handler = new LoginRequestHandler(Factory, _configuration, Services, new HttpContextAccessor());

            await Assert.ThrowsAsync<BadHttpRequestException>(
                () => handler.Handle(
                    new LoginRequest { Username = "user.a", Password = "رمز" }, CancellationToken.None));
        }

        [Fact]
        public async Task Login_MissingAuthenticationTokenHeader_ThrowsBadHttpRequest()
        {
            _httpStub.Response = JsonResponse("""{"UserName":"user.a"}""");
            var handler = new LoginRequestHandler(Factory, _configuration, Services, new HttpContextAccessor());

            await Assert.ThrowsAsync<BadHttpRequestException>(
                () => handler.Handle(
                    new LoginRequest { Username = "user.a", Password = "secret" }, CancellationToken.None));
        }

        [Fact]
        public async Task Login_RequestWithoutCredentials_SkipsEndUserHeaders()
        {
            _httpStub.Response = JsonResponse(
                """{"UserName":"user.a"}""",
                [new KeyValuePair<string, string>("authenticationToken", "t")]);
            var handler = new LoginRequestHandler(Factory, _configuration, Services, new HttpContextAccessor());

            await handler.Handle(new LoginRequest { Username = "u", Password = "p" }, CancellationToken.None);

            Assert.False(_httpStub.LastRequest!.Headers.Contains("EndUserIP"));
            Assert.False(_httpStub.LastRequest.Headers.Contains("User-Agent"));
        }

        // --- MyBimegozarCodesRequestHandler ---

        [Fact]
        public async Task MyBimegozarCodes_PartyResolved_ReturnsOwnCode()
        {
            _httpStub.Response = JsonResponse(
                """[{"Id":8081654,"Name":"کاربر","LastName":"تستی","BirthYear":1370,"BirthMonth":5,"BirthDay":15}]""");
            var handler = new MyBimegozarCodesRequestHandler(Factory, _configuration, Services);
            var request = new MyBimegozarCodesRequest
            {
                PartyInquiry = new PartyInquiryByUniqueIdentifierRequest { NationalCode = "0012345678" }
            };

            var result = await handler.Handle(request, CancellationToken.None);

            var option = Assert.Single(result.BimegozarCodes);
            Assert.Equal("8081654", option.Code);
            Assert.Equal("1370/05/15", option.BirthDate);
        }

        [Fact]
        public async Task MyBimegozarCodes_PartyMissing_ReturnsEmptyResponse()
        {
            _httpStub.Response = JsonResponse("""[]""");
            var handler = new MyBimegozarCodesRequestHandler(Factory, _configuration, Services);
            var request = new MyBimegozarCodesRequest
            {
                PartyInquiry = new PartyInquiryByUniqueIdentifierRequest { NationalCode = "0012345678" }
            };

            var result = await handler.Handle(request, CancellationToken.None);

            Assert.Empty(result.BimegozarCodes);
        }

        // --- AppLoginRequestHandler ---

        [Fact]
        public async Task AppLogin_WithAppTokenHeader_ReturnsAppToken()
        {
            _httpStub.Response = JsonResponse(
                """{}""",
                [new KeyValuePair<string, string>("appToken", "app-999")]);
            var handler = new AppLoginRequestHandler(Factory, _configuration, Services);

            var result = await handler.Handle(new AppLoginRequest(), CancellationToken.None);

            Assert.Equal("app-999", result.AppToken);
            Assert.Equal("Sales", _httpStub.LastRequest!.Headers.GetValues("appname").Single());
        }

        [Fact]
        public async Task AppLogin_MissingCredentialsConfiguration_Throws()
        {
            var configuration = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?> { ["ApiManagerUrl"] = "https://unit.test/api" })
                .Build();
            var handler = new AppLoginRequestHandler(Factory, configuration, Services);

            await Assert.ThrowsAsync<InvalidOperationException>(
                () => handler.Handle(new AppLoginRequest(), CancellationToken.None));
        }

        [Fact]
        public async Task AppLogin_MissingAppTokenHeader_ThrowsBadHttpRequest()
        {
            _httpStub.Response = JsonResponse("""{}""");
            var handler = new AppLoginRequestHandler(Factory, _configuration, Services);

            await Assert.ThrowsAsync<BadHttpRequestException>(
                () => handler.Handle(new AppLoginRequest(), CancellationToken.None));
        }
    }
}
