using InsuranceSite.BackEnd.Application.Common.Abstractions.CQRS;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Base;
using InsuranceSite.BackEnd.Infrastructure.Annotations;
using InsuranceSite.BackEnd.Infrastructure.Handlers.ExternalApiHandlers.Base;
using InsuranceSite.BackEnd.Infrastructure.Services.HttpClient;

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

using Moq;

using System.Net;
using System.Text;

using Xunit;

namespace InsuranceSite.BackEnd.InfrastructureTest.Handlers
{
    public class BaseExternalApiRequestHandlerTests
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

        private sealed class SampleItem
        {
            public int Id { get; set; }
            public string Name { get; set; } = string.Empty;
        }

        private sealed class FilterableRequest : BaseExternalApiRequest<List<SampleItem>>, ICustomFilterableRequest<SampleItem>
        {
            [QueryStringParam]
            public string? Filter { get; set; }

            public Func<SampleItem, bool>? CustomFilter { get; set; }
        }

        private sealed class PlainRequest : BaseExternalApiRequest<List<SampleItem>>
        {
        }

        private sealed class TestRequestHandler<TRequest> : BaseExternalApiRequestHandler<TRequest, List<SampleItem>>
            where TRequest : BaseExternalApiRequest<List<SampleItem>>
        {
            public TestRequestHandler(IConfiguration configuration, IEitHttpClientFactory factory, IServiceProvider services)
                : base(configuration, factory, services)
            {
            }

            protected override Task<List<SampleItem>> ProcessRequest(TRequest request, CancellationToken cancellationToken) =>
                Task.FromResult(new List<SampleItem>());

            public Task<List<SampleItem>> ExposeProcessResponse(
                List<SampleItem> response,
                TRequest request,
                CancellationToken cancellationToken)
                => ProcessResponse(response, request, cancellationToken);
        }

        private sealed class NonGenericRequestHandler : BaseExternalApiRequestHandler<PlainRequest>
        {
            public NonGenericRequestHandler(IConfiguration configuration, IEitHttpClientFactory factory, IServiceProvider services)
                : base(configuration, factory, services)
            {
            }

            public int Processed { get; private set; }

            protected override Task ProcessRequest(PlainRequest request, CancellationToken cancellationToken)
            {
                Processed++;
                return Task.CompletedTask;
            }
        }

        private readonly StubHttpMessageHandler _httpStub = new();

        private TestRequestHandler<TRequest> CreateHandler<TRequest>()
            where TRequest : BaseExternalApiRequest<List<SampleItem>>
        {
            var configuration = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?> { ["ApiManagerUrl"] = ApiUrl })
                .Build();
            var factory = new Mock<IEitHttpClientFactory>();
            factory.Setup(f => f.CreateClient(It.IsAny<string>())).Returns(new HttpClient(_httpStub));
            return new TestRequestHandler<TRequest>(configuration, factory.Object, new ServiceCollection().BuildServiceProvider());
        }

        private static HttpResponseMessage JsonResponse(string json) =>
            new(HttpStatusCode.OK) { Content = new StringContent(json, Encoding.UTF8, "application/json") };

        [Fact]
        public async Task Handle_ValidatesThenProcesses()
        {
            var configuration = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?> { ["ApiManagerUrl"] = ApiUrl })
                .Build();
            var factory = new Mock<IEitHttpClientFactory>();
            factory.Setup(f => f.CreateClient(It.IsAny<string>())).Returns(new HttpClient(_httpStub));
            var handler = new NonGenericRequestHandler(configuration, factory.Object, new ServiceCollection().BuildServiceProvider());

            await handler.Handle(new PlainRequest(), CancellationToken.None);

            Assert.Equal(1, handler.Processed);
        }

        [Fact]
        public async Task ProcessResponse_WithCustomFilter_FiltersItemsOfMatchingType()
        {
            var handler = CreateHandler<FilterableRequest>();
            var response = new List<SampleItem>
            {
                new SampleItem { Id = 1, Name = "keep" },
                new SampleItem { Id = 2, Name = "drop" }
            };
            var request = new FilterableRequest { CustomFilter = item => item.Name == "keep" };

            var result = await handler.ExposeProcessResponse(response, request, CancellationToken.None);

            var kept = Assert.Single(result);
            Assert.Equal("keep", kept.Name);
        }

        [Fact]
        public async Task ProcessResponse_NullCustomFilter_ReturnsOriginal()
        {
            var handler = CreateHandler<FilterableRequest>();
            var response = new List<SampleItem> { new SampleItem { Id = 1 } };
            var request = new FilterableRequest();

            var result = await handler.ExposeProcessResponse(response, request, CancellationToken.None);

            Assert.Same(response, result);
        }

        [Fact]
        public async Task ProcessResponse_NonFilterableRequest_ReturnsOriginal()
        {
            var handler = CreateHandler<PlainRequest>();
            var response = new List<SampleItem> { new SampleItem { Id = 1 } };
            var request = new PlainRequest();

            var result = await handler.ExposeProcessResponse(response, request, CancellationToken.None);

            Assert.Same(response, result);
        }
    }
}
