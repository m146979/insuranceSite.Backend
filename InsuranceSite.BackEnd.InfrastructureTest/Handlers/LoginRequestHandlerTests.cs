using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Login;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.Login;
using InsuranceSite.BackEnd.Common.Routes;
using InsuranceSite.BackEnd.Infrastructure.Handlers.ExternalApiHandlers.Authentication.Login;
using InsuranceSite.BackEnd.Infrastructure.Services.HttpClient;

using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

using Moq;

using System.Net;
using System.Text;

using Xunit;

namespace InsuranceSite.BackEnd.InfrastructureTest.Handlers
{
    public class LoginRequestHandlerTests
    {
        private const string ApiUrl = "https://unit.test/api";

        private sealed class StubHttpMessageHandler : HttpMessageHandler
        {
            public HttpRequestMessage? LastRequest { get; private set; }
            private HttpResponseMessage _response = new(HttpStatusCode.OK);

            public void Respond(HttpResponseMessage response) => _response = response;

            protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
            {
                LastRequest = request;
                return Task.FromResult(_response);
            }
        }

        private static readonly StubHttpMessageHandler _httpStub = new();
        private static readonly HttpContextAccessor _accessor = new();

        private static LoginRequestHandler CreateHandler()
        {
            var configuration = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?> { ["ApiManagerUrl"] = ApiUrl })
                .Build();
            var factory = new Mock<IEitHttpClientFactory>();
            factory.Setup(f => f.CreateClient(It.IsAny<string>())).Returns(new HttpClient(_httpStub));
            return new LoginRequestHandler(factory.Object, configuration, new ServiceCollection().BuildServiceProvider(), _accessor);
        }

        private static HttpResponseMessage LoginJson(HttpStatusCode status = HttpStatusCode.OK) =>
            new(status)
            {
                Content = new StringContent("""{"userId":"1","userName":"user.a"}""", Encoding.UTF8, "application/json"),
                Headers = { { "authenticationToken", "token-from-header" } }
            };

        [Fact]
        public async Task Handle_Success_ExtractsTokenFromResponseHeader()
        {
            _httpStub.Respond(LoginJson());
            var handler = CreateHandler();
            var request = new LoginRequest { Username = "user.a", Password = "Secret!1", AppToken = "app" };

            var response = await handler.Handle(request, CancellationToken.None);

            Assert.Equal("token-from-header", response.AuthenticationToken);
            Assert.Equal("user.a", response.UserName);
        }

        [Fact]
        public async Task Handle_SuccessWithoutTokenHeader_Throws()
        {
            _httpStub.Respond(new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent("""{"userId":"1"}""", Encoding.UTF8, "application/json")
            });
            var handler = CreateHandler();

            await Assert.ThrowsAnyAsync<Exception>(
                () => handler.Handle(new LoginRequest { Username = "u", Password = "p", AppToken = "a" }, CancellationToken.None));
        }

        [Fact]
        public async Task Handle_ErrorStatus_ThrowsExternalApiException()
        {
            _httpStub.Respond(new HttpResponseMessage(HttpStatusCode.Unauthorized)
            {
                Content = new StringContent("wrong password", Encoding.UTF8, "text/plain")
            });
            var handler = CreateHandler();

            await Assert.ThrowsAnyAsync<Exception>(
                () => handler.Handle(new LoginRequest { Username = "u", Password = "p", AppToken = "a" }, CancellationToken.None));
        }

        [Fact]
        public async Task Handle_EmptyResponse_ReturnsNull()
        {
            _httpStub.Respond(new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(string.Empty, Encoding.UTF8, "application/json")
            });
            var handler = CreateHandler();

            var response = await handler.Handle(new LoginRequest { Username = "u", Password = "p", AppToken = "a" }, CancellationToken.None);

            Assert.Null(response);
        }

        [Fact]
        public async Task Handle_NonAsciiPassword_Throws()
        {
            var handler = CreateHandler();

            await Assert.ThrowsAnyAsync<Exception>(
                () => handler.Handle(new LoginRequest { Username = "u", Password = "رمز", AppToken = "a" }, CancellationToken.None));
        }

        [Fact]
        public async Task Handle_HeadersContainCredentialsAndUserContext()
        {
            _httpStub.Respond(LoginJson());
            var handler = CreateHandler();

            await handler.Handle(new LoginRequest { Username = "user.a", Password = "Secret!1", AppToken = "app-token" }, CancellationToken.None);

            var sent = _httpStub.LastRequest!;
            Assert.Equal("user.a", sent.Headers.GetValues("username").Single());
            Assert.Equal("Secret!1", sent.Headers.GetValues("password").Single());
            Assert.Equal("app-token", sent.Headers.GetValues("apptoken").Single());
            Assert.Contains(ApiManagerRoutes.LoginRoute, sent.RequestUri!.ToString());
        }

        [Fact]
        public async Task Handle_WithHttpContext_AppliesClientContextHeaders()
        {
            var context = new DefaultHttpContext();
            context.Connection.RemoteIpAddress = System.Net.IPAddress.Parse("192.0.2.1");
            context.Request.Headers.UserAgent = "TestBrowser/2.0";
            _accessor.HttpContext = context;
            _httpStub.Respond(LoginJson());
            var handler = CreateHandler();

            await handler.Handle(new LoginRequest { Username = "u", Password = "p", AppToken = "a" }, CancellationToken.None);

            var sent = _httpStub.LastRequest!;
            Assert.True(sent.Headers.Contains("EndUserIP"));
            Assert.True(sent.Headers.Contains("User-Agent"));
        }

        [Fact]
        public async Task Handle_NullRequest_Throws()
        {
            var handler = CreateHandler();
            await Assert.ThrowsAsync<ArgumentNullException>(
                () => handler.Handle(null!, CancellationToken.None));
        }
    }
}
