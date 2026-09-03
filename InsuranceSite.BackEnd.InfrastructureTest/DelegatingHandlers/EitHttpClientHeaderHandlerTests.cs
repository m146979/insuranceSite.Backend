using InsuranceSite.BackEnd.Application.Services.Authentication;
using InsuranceSite.BackEnd.Infrastructure.DelegatingHandlers.HttpClient;

using System.Net;

using Xunit;

namespace InsuranceSite.BackEnd.InfrastructureTest.DelegatingHandlers
{
    public class EitHttpClientHeaderHandlerTests
    {
        private sealed class CapturingHandler : HttpMessageHandler
        {
            public HttpRequestMessage? LastRequest { get; private set; }

            protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
            {
                LastRequest = request;
                return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK));
            }
        }

        private static (HttpClient Client, CapturingHandler Inner) CreateClient(RequestHeaderContext context)
        {
            var inner = new CapturingHandler();
            var handler = new EitHttpClientHeaderHandler(context) { InnerHandler = inner };
            return (new HttpClient(handler), inner);
        }

        [Fact]
        public async Task SendAsync_PropagatesAllAuthHeaders()
        {
            var context = new RequestHeaderContext();
            context.SetAuthenticationToken("auth-1");
            context.SetAppToken("app-1");
            context.SetCorpId("7");
            var (client, inner) = CreateClient(context);

            await client.GetAsync("https://unit.test/");

            var request = inner.LastRequest!;
            Assert.Equal("auth-1", request.Headers.GetValues("authenticationToken").Single());
            Assert.Equal("app-1", request.Headers.GetValues("appToken").Single());
            Assert.Equal("7", request.Headers.GetValues("corpId").Single());
        }

        [Fact]
        public async Task SendAsync_NoHeadersSet_SendsNoAuthHeaders()
        {
            var (client, inner) = CreateClient(new RequestHeaderContext());

            await client.GetAsync("https://unit.test/");

            var request = inner.LastRequest!;
            Assert.False(request.Headers.Contains("authenticationToken"));
            Assert.False(request.Headers.Contains("appToken"));
            Assert.False(request.Headers.Contains("corpId"));
        }

        [Fact]
        public async Task SendAsync_EmptyHeaderValues_AreSkipped()
        {
            var context = new RequestHeaderContext();
            context.SetAuthenticationToken("");
            context.SetAppToken("app-1");
            var (client, inner) = CreateClient(context);

            await client.GetAsync("https://unit.test/");

            var request = inner.LastRequest!;
            Assert.False(request.Headers.Contains("authenticationToken"));
            Assert.Equal("app-1", request.Headers.GetValues("appToken").Single());
        }
    }
}
