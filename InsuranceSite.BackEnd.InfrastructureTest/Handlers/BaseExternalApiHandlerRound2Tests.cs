using System.Net;
using System.Text;

using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Base;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.BaseInfo;
using InsuranceSite.BackEnd.Application.Services.Authentication.Interfaces;
using InsuranceSite.BackEnd.Common.Exceptions;
using InsuranceSite.BackEnd.Infrastructure.Annotations;
using InsuranceSite.BackEnd.Infrastructure.Handlers.ExternalApiHandlers.Base;
using InsuranceSite.BackEnd.Infrastructure.Services.HttpClient;

using FluentValidation;

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

using Moq;

using Xunit;

namespace InsuranceSite.BackEnd.InfrastructureTest.Handlers
{
    public class BaseExternalApiHandlerRound2Tests
    {
        private const string ApiUrl = "https://unit.test/api";

        private readonly Mock<IAuthHeadersAccessor> _authHeaders = new();
        private readonly StubHttpMessageHandler _httpStub = new();

        public BaseExternalApiHandlerRound2Tests()
        {
            _authHeaders.Setup(a => a.GetAuthenticationToken()).Returns("auth-token");
            _authHeaders.Setup(a => a.GetAppToken()).Returns("app-token");
            _authHeaders.Setup(a => a.GetCorpId()).Returns("1");
            _authHeaders.Setup(a => a.GetContractId()).ReturnsAsync("2");
        }

        private TestHandler CreateHandler(string url = ApiUrl, Action<IServiceCollection>? configureServices = null)
        {
            var configuration = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?> { ["ApiManagerUrl"] = url })
                .Build();

            var factory = new Mock<IEitHttpClientFactory>();
            factory.Setup(f => f.CreateClient(It.IsAny<string>())).Returns(new HttpClient(_httpStub));

            IServiceCollection services = new ServiceCollection();
            services.AddSingleton(_authHeaders.Object);
            configureServices?.Invoke(services);

            return new TestHandler(configuration, factory.Object, services.BuildServiceProvider());
        }

        private static HttpResponseMessage JsonResponse(string json) =>
            new(HttpStatusCode.OK) { Content = new StringContent(json, Encoding.UTF8, "application/json") };

        private static HttpResponseMessage TextResponse(HttpStatusCode status, string text) =>
            new(status) { Content = new StringContent(text, Encoding.UTF8, "text/plain") };

        private static string? Query(HttpRequestMessage request, string key)
        {
            var query = request.RequestUri?.Query.TrimStart('?') ?? string.Empty;
            return query.Split('&', StringSplitOptions.RemoveEmptyEntries)
                .Select(p => p.Split('=', 2))
                .Where(p => p.Length == 2 && Uri.UnescapeDataString(p[0]).Equals(key, StringComparison.OrdinalIgnoreCase))
                .Select(p => Uri.UnescapeDataString(p[1]))
                .FirstOrDefault();
        }

        [Fact]
        public async Task ODataTopSkipOrderBySelectExpandCount_AreMapped()
        {
            _httpStub.Respond(JsonResponse("""{"Name":"odata"}"""));
            var handler = CreateHandler();

            await handler.SendGetAsync<ODataRequest, SampleResponse>(new ODataRequest
            {
                Top = 10,
                Skip = 5,
                OrderBy = "Name desc",
                Select = "Name",
                Expand = "Details",
                Count = true
            });

            var sent = _httpStub.LastRequest!;
            Assert.Equal("10", Query(sent, "$top"));
            Assert.Equal("5", Query(sent, "$skip"));
            Assert.Equal("Name desc", Query(sent, "$orderby"));
            Assert.Equal("Name", Query(sent, "$select"));
            Assert.Equal("Details", Query(sent, "$expand"));
            Assert.Equal("TRUE", Query(sent, "$count"));
        }

        [Fact]
        public async Task DateTimeQueryStringParam_IsFormattedInvariant()
        {
            _httpStub.Respond(JsonResponse("""{"Name":"date"}"""));
            var handler = CreateHandler();

            await handler.SendGetAsync<DateQueryRequest, SampleResponse>(
                new DateQueryRequest { From = new DateTime(2026, 1, 2, 3, 4, 5) });

            Assert.Equal("2026-01-02T03:04:05", Query(_httpStub.LastRequest!, "FROM"));
        }

        [Fact]
        public async Task BodyParam_NonStringValue_IsSerialized()
        {
            _httpStub.Respond(JsonResponse("""{"Name":"body"}"""));
            var handler = CreateHandler();

            await handler.SendPostAsync<ComplexBodyRequest, SampleResponse>(
                new ComplexBodyRequest { Payload = new Dictionary<string, int> { ["a"] = 1 }, Empty = " " });

            var body = _httpStub.LastBody!;
            Assert.Contains("\"PAYLOAD\":", body);
            Assert.DoesNotContain("EMPTY", body); // whitespace string body param skipped
        }

        [Fact]
        public async Task RequestCorpId_TakesPrecedenceOverAccessor()
        {
            _httpStub.Respond(JsonResponse("""{"Name":"corp"}"""));
            var handler = CreateHandler();

            var request = new DynamicRequest();
            request.HeaderParameters["corpid"] = "42";

            await handler.SendGetAsync<DynamicRequest, SampleResponse>(request);

            Assert.Equal("42", _httpStub.LastRequest!.Headers.GetValues("corpId").Single());
        }

        [Fact]
        public async Task RequestCorpId_Zero_FallsBackToAccessor()
        {
            _httpStub.Respond(JsonResponse("""{"Name":"corp"}"""));
            var handler = CreateHandler();

            var request = new DynamicRequest();
            request.HeaderParameters["corpid"] = "0";

            await handler.SendGetAsync<DynamicRequest, SampleResponse>(request);

            Assert.Equal("1", _httpStub.LastRequest!.Headers.GetValues("corpId").Single());
        }

        [Fact]
        public async Task HeaderParam_EmptyValue_IsNotSent()
        {
            _httpStub.Respond(JsonResponse("""{"Name":"header"}"""));
            var handler = CreateHandler();

            await handler.SendGetAsync<HeaderRequest, SampleResponse>(new HeaderRequest { Value = "" });

            Assert.False(_httpStub.LastRequest!.Headers.Contains("VALUE"));
        }

        [Fact]
        public async Task UrlWithExistingQuestionMark_UsesAmpersand()
        {
            _httpStub.Respond(JsonResponse("""{"Name":"sep"}"""));
            var handler = CreateHandler(ApiUrl + "?existing=1");

            await handler.SendGetAsync<QueryRequest, SampleResponse>(new QueryRequest { Filter = "x" });

            var sent = _httpStub.LastRequest!;
            Assert.Contains("?existing=1&FILTER=x", sent.RequestUri!.ToString());
        }

        [Fact]
        public async Task BooleanResponse_NonBoolContent_ReturnsNull()
        {
            _httpStub.Respond(JsonResponse("\"not-a-bool\""));
            var handler = CreateHandler();

            var result = await handler.SendGetAsync<QueryRequest, BooleanResponse>(new QueryRequest());

            Assert.Null(result);
        }

        [Fact]
        public async Task GetWithBodyParams_SendsNoBody()
        {
            _httpStub.Respond(JsonResponse("""{"Name":"nobody"}"""));
            var handler = CreateHandler();

            await handler.SendGetAsync<BodyRequest, SampleResponse>(new BodyRequest { Title = "hello" });

            Assert.Null(_httpStub.LastRequest!.Content);
        }

        [Fact]
        public async Task ValidateRequest_NullRequest_Throws()
        {
            var handler = CreateHandler();
            await Assert.ThrowsAsync<ArgumentNullException>(
                () => handler.ExposeValidateRequest<QueryRequest>(null!, CancellationToken.None));
        }

        [Fact]
        public async Task ValidateRequest_NoValidatorRegistered_Passes()
        {
            var handler = CreateHandler();
            await handler.ExposeValidateRequest(new QueryRequest(), CancellationToken.None);
        }

        [Fact]
        public async Task ValidateRequest_InvalidRequest_ThrowsFluentValidationException()
        {
            _httpStub.Respond(JsonResponse("""{"Name":"x"}"""));
            var handler = CreateHandler(configureServices: s =>
            {
                var validator = new InlineValidator<ValidatedRequest>();
                validator.RuleFor(x => x.Value).NotEmpty();
                s.AddSingleton<IValidator<ValidatedRequest>>(validator);
            });

            var ex = await Assert.ThrowsAsync<FluentValidation.ValidationException>(
                () => handler.ExposeValidateRequest(new ValidatedRequest { Value = "" }, CancellationToken.None));

            Assert.NotEmpty(ex.Errors);
        }

        [Fact]
        public async Task ValidateRequest_ValidRequest_Passes()
        {
            _httpStub.Respond(JsonResponse("""{"Name":"x"}"""));
            var handler = CreateHandler(configureServices: s =>
            {
                var validator = new InlineValidator<ValidatedRequest>();
                validator.RuleFor(x => x.Value).NotEmpty();
                s.AddSingleton<IValidator<ValidatedRequest>>(validator);
            });

            await handler.ExposeValidateRequest(new ValidatedRequest { Value = "ok" }, CancellationToken.None);
        }

        [Fact]
        public async Task HandlerWithoutAuthHeadersAccessor_ErrorStillHandled()
        {
            var configuration = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?> { ["ApiManagerUrl"] = ApiUrl })
                .Build();
            var factory = new Mock<IEitHttpClientFactory>();
            factory.Setup(f => f.CreateClient(It.IsAny<string>())).Returns(new HttpClient(_httpStub));
            var handler = new TestHandler(configuration, factory.Object, new ServiceCollection().BuildServiceProvider());

            _httpStub.Respond(TextResponse(HttpStatusCode.ServiceUnavailable, string.Empty));

            var ex = await Assert.ThrowsAsync<ExternalApiException>(
                () => handler.SendGetAsync<QueryRequest, SampleResponse>(new QueryRequest()));

            Assert.Equal(HttpStatusCode.ServiceUnavailable, ex.StatusCode);
            Assert.False(string.IsNullOrWhiteSpace(ex.Message));
        }

        private sealed class SampleResponse
        {
            public string Name { get; set; } = string.Empty;
        }

        private sealed class BooleanResponse : BaseBooleanResponse
        {
        }

        private sealed class ODataRequest
        {
            [ODataTop]
            public int? Top { get; set; }

            [ODataSkip]
            public int? Skip { get; set; }

            [ODataOrderBy]
            public string? OrderBy { get; set; }

            [ODataSelect]
            public string? Select { get; set; }

            [ODataExpand]
            public string? Expand { get; set; }

            [ODataCount]
            public bool? Count { get; set; }
        }

        private sealed class DateQueryRequest
        {
            [QueryStringParam]
            public DateTime From { get; set; }
        }

        private sealed class ComplexBodyRequest
        {
            [BodyParam]
            public Dictionary<string, int>? Payload { get; set; }

            [BodyParam]
            public string? Empty { get; set; }
        }

        private sealed class DynamicRequest : IDynamicExternalApiRequest
        {
            public Dictionary<string, string> QueryParameters { get; } = [];
            public Dictionary<string, string> HeaderParameters { get; } = [];
            public Dictionary<string, string> RouteParameters { get; } = [];
            public Dictionary<string, object> BodyParameters { get; } = [];
            public Dictionary<string, string> ODataParameters { get; } = [];
        }

        private sealed class HeaderRequest
        {
            [HeaderParam]
            public string? Value { get; set; }
        }

        private sealed class QueryRequest
        {
            [QueryStringParam]
            public string? Filter { get; set; }
        }

        private sealed class BodyRequest
        {
            [BodyParam]
            public string? Title { get; set; }
        }

        private sealed class ValidatedRequest
        {
            public string Value { get; set; } = string.Empty;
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

        private sealed class TestHandler : BaseExternalApiHandler
        {
            public TestHandler(
                IConfiguration configuration,
                IEitHttpClientFactory httpClientFactory,
                IServiceProvider serviceProvider)
                : base(configuration, httpClientFactory, serviceProvider)
            {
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

            public Task ExposeValidateRequest<TRequest>(TRequest request, CancellationToken cancellationToken)
                => ValidateRequest(request, cancellationToken);
        }
    }
}
