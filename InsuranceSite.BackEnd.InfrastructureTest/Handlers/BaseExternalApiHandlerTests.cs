using System.Net;
using System.Text;

using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Base;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.BaseInfo;
using InsuranceSite.BackEnd.Application.Services.Authentication.Interfaces;
using InsuranceSite.BackEnd.Common.Exceptions;
using InsuranceSite.BackEnd.Infrastructure.Annotations;
using InsuranceSite.BackEnd.Infrastructure.Handlers.ExternalApiHandlers.Base;
using InsuranceSite.BackEnd.Infrastructure.Services.HttpClient;

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

using Moq;

using Xunit;

namespace InsuranceSite.BackEnd.InfrastructureTest.Handlers
{
    public class BaseExternalApiHandlerTests
    {
        private const string ApiUrl = "https://unit.test/api";

        private readonly Mock<IAuthHeadersAccessor> _authHeaders = new();
        private readonly StubHttpMessageHandler _httpStub = new();

        public BaseExternalApiHandlerTests()
        {
            _authHeaders.Setup(a => a.GetAuthenticationToken()).Returns("auth-token");
            _authHeaders.Setup(a => a.GetAppToken()).Returns("app-token");
            _authHeaders.Setup(a => a.GetCorpId()).Returns("1");
            _authHeaders.Setup(a => a.GetContractId()).ReturnsAsync("2");
        }

        private TestHandler CreateHandler(string url = ApiUrl)
        {
            var configuration = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?> { ["ApiManagerUrl"] = url })
                .Build();

            var httpClient = new HttpClient(_httpStub);
            var factory = new Mock<IEitHttpClientFactory>();
            factory.Setup(f => f.CreateClient(It.IsAny<string>())).Returns(httpClient);

            var services = new ServiceCollection()
                .AddSingleton(_authHeaders.Object)
                .BuildServiceProvider();

            return new TestHandler(configuration, factory.Object, services, _authHeaders.Object);
        }

        [Fact]
        public async Task SendHttpRequestAsync_GetWithQueryString_SendsEncodedUrlAndDeserializesResponse()
        {
            _httpStub.Respond(JsonResponse("""{"Name":"n","Count":3}"""));
            var handler = CreateHandler();

            var result = await handler.SendGetAsync<QueryRequest, SampleResponse>(new QueryRequest { Filter = "a b", Take = 5 });

            Assert.NotNull(result);
            Assert.Equal("n", result!.Name);
            Assert.Equal(3, result.Count);

            var sent = _httpStub.LastRequest!;
            Assert.Equal("a b", Query(sent, "FILTER"));
            Assert.Equal("5", Query(sent, "TAKE"));
        }

        [Fact]
        public async Task SendHttpRequestAsync_RouteAndHeaderParams_AreApplied()
        {
            _httpStub.Respond(JsonResponse("""{"Name":"x"}"""));
            var handler = CreateHandler(ApiUrl + "/{ID}");

            await handler.SendGetAsync<RouteRequest, SampleResponse>(new RouteRequest { Id = 42, Secret = "s3cr3t" });

            var sent = _httpStub.LastRequest!;
            Assert.Equal(ApiUrl + "/42", sent.RequestUri!.ToString());
            Assert.Equal("s3cr3t", sent.Headers.GetValues("SECRET").Single());
            Assert.Equal("auth-token", sent.Headers.GetValues("authenticationToken").Single());
            Assert.Equal("app-token", sent.Headers.GetValues("appToken").Single());
            Assert.Equal("1", sent.Headers.GetValues("corpId").Single());
            Assert.Equal("2", sent.Headers.GetValues("contractId").Single());
        }

        [Fact]
        public async Task SendHttpRequestAsync_PostWithBody_SerializesCamelCaseJson()
        {
            _httpStub.Respond(JsonResponse("""{"Name":"created"}"""));
            var handler = CreateHandler();

            var result = await handler.SendPostAsync<BodyRequest, SampleResponse>(new BodyRequest { Title = "hello" });

            Assert.NotNull(result);
            var body = _httpStub.LastBody!;
            Assert.Contains("\"TITLE\":\"hello\"", body);
        }

        [Fact]
        public async Task SendHttpRequestAsync_DynamicRequest_ParametersAreCopied()
        {
            _httpStub.Respond(JsonResponse("""{"Name":"dyn"}"""));
            var handler = CreateHandler(ApiUrl + "/{ROUTE}");

            var request = new DynamicRequest();
            request.RouteParameters["ROUTE"] = "seg1";
            request.QueryParameters["Q"] = "v";
            request.HeaderParameters["X-Custom"] = "h";
            request.ODataParameters["$filter"] = "Name eq 'x'";

            await handler.SendGetAsync<DynamicRequest, SampleResponse>(request);

            var sent = _httpStub.LastRequest!;
            Assert.Contains("/seg1", sent.RequestUri!.ToString());
            Assert.Equal("v", Query(sent, "Q"));
            Assert.Equal("h", sent.Headers.GetValues("X-Custom").Single());
            Assert.Equal("Name eq 'x'", Query(sent, "$filter"));
        }

        [Fact]
        public async Task SendHttpRequestAsync_ErrorStatus_ThrowsExternalApiExceptionWithBodyMessage()
        {
            _httpStub.Respond(TextResponse(HttpStatusCode.NotFound, "resource missing"));
            var handler = CreateHandler();

            var ex = await Assert.ThrowsAsync<ExternalApiException>(
                () => handler.SendGetAsync<QueryRequest, SampleResponse>(new QueryRequest()));

            Assert.Equal(HttpStatusCode.NotFound, ex.StatusCode);
            Assert.Equal("resource missing", ex.Message);
        }

        [Theory]
        [InlineData(HttpStatusCode.BadRequest)]
        [InlineData(HttpStatusCode.Forbidden)]
        [InlineData(HttpStatusCode.InternalServerError)]
        [InlineData(HttpStatusCode.NotImplemented)]
        [InlineData(HttpStatusCode.BadGateway)]
        [InlineData(HttpStatusCode.ServiceUnavailable)]
        public async Task SendHttpRequestAsync_DefaultErrorMessages_MapToExternalApiException(HttpStatusCode status)
        {
            _httpStub.Respond(TextResponse(status, string.Empty));
            var handler = CreateHandler();

            var ex = await Assert.ThrowsAsync<ExternalApiException>(
                () => handler.SendGetAsync<QueryRequest, SampleResponse>(new QueryRequest()));

            Assert.Equal(status, ex.StatusCode);
            Assert.False(string.IsNullOrWhiteSpace(ex.Message));
        }

        [Fact]
        public async Task SendHttpRequestAsync_UnauthorizedWithoutTokens_ThrowsAuthenticationFailed()
        {
            _authHeaders.Setup(a => a.GetAuthenticationToken()).Returns((string?)null);
            _authHeaders.Setup(a => a.GetAppToken()).Returns((string?)null);
            _httpStub.Respond(TextResponse(HttpStatusCode.Unauthorized, "denied"));
            var handler = CreateHandler();

            var ex = await Assert.ThrowsAsync<ExternalApiException>(
                () => handler.SendGetAsync<QueryRequest, SampleResponse>(new QueryRequest()));

            Assert.Contains("Authentication failed", ex.Message);
        }

        [Fact]
        public async Task SendHttpRequestAsync_UnauthorizedWithTokens_UsesUpstreamMessage()
        {
            _httpStub.Respond(TextResponse(HttpStatusCode.Unauthorized, "token expired"));
            var handler = CreateHandler();

            var ex = await Assert.ThrowsAsync<ExternalApiException>(
                () => handler.SendGetAsync<QueryRequest, SampleResponse>(new QueryRequest()));

            Assert.Equal("token expired", ex.Message);
        }

        [Fact]
        public async Task SendHttpRequestAsync_EmptyBody_ReturnsNull()
        {
            _httpStub.Respond(TextResponse(HttpStatusCode.OK, string.Empty));
            var handler = CreateHandler();

            var result = await handler.SendGetAsync<QueryRequest, SampleResponse>(new QueryRequest());

            Assert.Null(result);
        }

        [Fact]
        public async Task SendHttpRequestAsync_BooleanResponse_ParsesQuotedBool()
        {
            _httpStub.Respond(JsonResponse("\"true\""));
            var handler = CreateHandler();

            var result = await handler.SendGetAsync<QueryRequest, BooleanResponse>(new QueryRequest());

            Assert.NotNull(result);
            Assert.True(result!.Value);
        }

        [Fact]
        public async Task SendHttpRequestAsync_PdfResponse_ReturnsRawBytes()
        {
            _httpStub.Respond(new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new ByteArrayContent([0x25, 0x50, 0x44, 0x46])
            });
            var handler = CreateHandler();

            var result = await handler.SendGetAsync<PdfRequest, byte[]>(new PdfRequest());

            Assert.NotNull(result);
            Assert.Equal([0x25, 0x50, 0x44, 0x46], result!);
        }

        [Fact]
        public void ApiManagerUrl_WhenMissing_Throws()
        {
            var configuration = new ConfigurationBuilder().Build();
            var factory = new Mock<IEitHttpClientFactory>();
            factory.Setup(f => f.CreateClient(It.IsAny<string>())).Returns(new HttpClient(_httpStub));

            var handler = new TestHandler(configuration, factory.Object, new ServiceCollection().BuildServiceProvider(), _authHeaders.Object);

            Assert.Throws<InvalidOperationException>(() => handler.ExposeApiManagerUrl());
        }

        [Fact]
        public async Task SendHttpRequestAsync_NullRequest_Throws()
        {
            var handler = CreateHandler();
            await Assert.ThrowsAsync<ArgumentNullException>(
                () => handler.SendGetAsync<QueryRequest, SampleResponse>(null!));
        }

        private static HttpResponseMessage JsonResponse(string json) =>
            new(HttpStatusCode.OK)
            {
                Content = new StringContent(json, Encoding.UTF8, "application/json")
            };

        private static HttpResponseMessage TextResponse(HttpStatusCode status, string text) =>
            new(status)
            {
                Content = new StringContent(text, Encoding.UTF8, "text/plain")
            };

        private static string? Query(HttpRequestMessage request, string key)
        {
            var query = request.RequestUri?.Query.TrimStart('?') ?? string.Empty;
            return query.Split('&', StringSplitOptions.RemoveEmptyEntries)
                .Select(p => p.Split('=', 2))
                .Where(p => p.Length == 2 && Uri.UnescapeDataString(p[0]).Equals(key, StringComparison.OrdinalIgnoreCase))
                .Select(p => Uri.UnescapeDataString(p[1]))
                .FirstOrDefault();
        }

        private sealed class StubHttpMessageHandler : HttpMessageHandler
        {
            public HttpRequestMessage? LastRequest { get; private set; }
            public string? LastBody { get; private set; }
            private HttpResponseMessage _response = new(HttpStatusCode.OK);

            public void Respond(HttpResponseMessage response) => _response = response;

            protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
            {
                LastRequest = request;
                if (request.Content != null)
                    LastBody = await request.Content.ReadAsStringAsync(cancellationToken);
                return _response;
            }
        }

        private sealed class SampleResponse
        {
            public string Name { get; set; } = string.Empty;
            public int Count { get; set; }
        }

        private sealed class BooleanResponse : BaseBooleanResponse
        {
        }

        private sealed class QueryRequest
        {
            [QueryStringParam]
            public string? Filter { get; set; }

            [QueryStringParam]
            public int? Take { get; set; }

            [ODataFilter]
            public string? ODataFilterValue { get; set; }
        }

        private sealed class RouteRequest
        {
            [UrlParam]
            public int Id { get; set; }

            [HeaderParam]
            public string? Secret { get; set; }
        }

        private sealed class BodyRequest
        {
            [BodyParam]
            public string? Title { get; set; }
        }

        private sealed class DynamicRequest : IDynamicExternalApiRequest
        {
            public Dictionary<string, string> QueryParameters { get; } = [];
            public Dictionary<string, string> HeaderParameters { get; } = [];
            public Dictionary<string, string> RouteParameters { get; } = [];
            public Dictionary<string, object> BodyParameters { get; } = [];
            public Dictionary<string, string> ODataParameters { get; } = [];
        }

        [PdfResponse]
        private sealed class PdfRequest
        {
        }

        private sealed class TestHandler : BaseExternalApiHandler
        {
            public TestHandler(
                IConfiguration configuration,
                IEitHttpClientFactory httpClientFactory,
                IServiceProvider serviceProvider,
                IAuthHeadersAccessor authHeadersAccessor)
                : base(configuration, httpClientFactory, serviceProvider)
            {
                ArgumentNullException.ThrowIfNull(authHeadersAccessor);
            }

            public string ExposeApiManagerUrl() => ApiManagerUrl;

            public Task<TResponse?> SendGetAsync<TRequest, TResponse>(TRequest request)
                where TRequest : class
                where TResponse : class
                => SendHttpRequestAsync<TRequest, TResponse>(HttpMethod.Get, ApiManagerUrl, request, CancellationToken.None);

            public Task<TResponse?> SendPostAsync<TRequest, TResponse>(TRequest request)
                where TRequest : class
                where TResponse : class
                => SendHttpRequestAsync<TRequest, TResponse>(HttpMethod.Post, ApiManagerUrl, request, CancellationToken.None);
        }
    }
}
