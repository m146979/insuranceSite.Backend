using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.BaseInfo.App;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.EitUsers;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Supervision;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.BaseInfo.App;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.EITUsers;
using InsuranceSite.BackEnd.Infrastructure.Handlers.ExternalApiHandlers.BaseInfo.App;
using InsuranceSite.BackEnd.Infrastructure.Handlers.ExternalApiHandlers.EitUsers;
using InsuranceSite.BackEnd.Infrastructure.Handlers.ExternalApiHandlers.Supervision;
using InsuranceSite.BackEnd.Infrastructure.Services.HttpClient;

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

using Moq;

using System.Net;
using System.Text;

using Xunit;

namespace InsuranceSite.BackEnd.ApiTest.Sweepers
{
    public class HandlerSweeperTests
    {
        private const string ApiUrl = "https://unit.test/api";

        private sealed class StubHttpMessageHandler : HttpMessageHandler
        {
            private HttpResponseMessage _response = new(HttpStatusCode.OK) { Content = new StringContent("", Encoding.UTF8, "application/json") };

            public void Respond(HttpResponseMessage response) => _response = response;

            protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) =>
                Task.FromResult(_response);
        }

        private readonly StubHttpMessageHandler _httpStub = new();

        private (IConfiguration Config, IEitHttpClientFactory Factory, IServiceProvider Services) CreateDeps()
        {
            var configuration = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?> { ["ApiManagerUrl"] = ApiUrl })
                .Build();
            var factory = new Mock<IEitHttpClientFactory>();
            factory.Setup(f => f.CreateClient(It.IsAny<string>())).Returns(new HttpClient(_httpStub));
            return (configuration, factory.Object, new ServiceCollection().BuildServiceProvider());
        }

        private THandler CreateHandler<THandler>() where THandler : class
        {
            var (config, factory, services) = CreateDeps();
            return (THandler)Activator.CreateInstance(typeof(THandler), config, factory, services)!;
        }

        private THandler CreateHandlerWithFactoryFirst<THandler>() where THandler : class
        {
            var (config, factory, services) = CreateDeps();
            return (THandler)Activator.CreateInstance(typeof(THandler), factory, config, services)!;
        }

        [Fact]
        public async Task GetSessionsODataHandler_ReturnsResponseOrDefault()
        {
            _httpStub.Respond(new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent("""[{"id":1,"userName":"user.a"}]""", Encoding.UTF8, "application/json")
            });
            var handler = CreateHandler<GetSessionsODataRequestHandler>();

            var result = await handler.Handle(new GetSessionsODataRequest(), CancellationToken.None);

            Assert.Single(result);
        }

        [Fact]
        public async Task GetSessionsODataHandler_EmptyResponse_ReturnsEmptyList()
        {
            _httpStub.Respond(new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(string.Empty, Encoding.UTF8, "application/json")
            });
            var handler = CreateHandler<GetSessionsODataRequestHandler>();

            var result = await handler.Handle(new GetSessionsODataRequest(), CancellationToken.None);

            Assert.Empty(result);
        }

        [Fact]
        public async Task EditClientAppHandler_ReturnsDetailOrDefault()
        {
            _httpStub.Respond(new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent("""{"appId":9}""", Encoding.UTF8, "application/json")
            });
            var handler = CreateHandlerWithFactoryFirst<EditClientAppRequestHandler>();

            var result = await handler.Handle(new EditClientAppRequest { AppId = 9 }, CancellationToken.None);

            Assert.NotNull(result);
        }

        [Fact]
        public async Task EditClientAppHandler_EmptyResponse_ReturnsDefaultInstance()
        {
            _httpStub.Respond(new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(string.Empty, Encoding.UTF8, "application/json")
            });
            var handler = CreateHandlerWithFactoryFirst<EditClientAppRequestHandler>();

            var result = await handler.Handle(new EditClientAppRequest { AppId = 9 }, CancellationToken.None);

            Assert.NotNull(result);
        }

        [Fact]
        public async Task UpdateClientAppHandler_ReturnsResponse()
        {
            _httpStub.Respond(new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent("""{"ok":true}""", Encoding.UTF8, "application/json")
            });
            var handler = CreateHandlerWithFactoryFirst<UpdateClientAppRequestHandler>();

            var result = await handler.Handle(new UpdateClientAppRequest { ClientAppId = 3 }, CancellationToken.None);

            Assert.NotNull(result);
        }
    }
}
