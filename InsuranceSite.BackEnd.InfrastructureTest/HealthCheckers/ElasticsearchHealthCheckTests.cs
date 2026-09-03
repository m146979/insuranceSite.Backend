using System.Net;

using InsuranceSite.BackEnd.Infrastructure.HealthChecks;

using Microsoft.Extensions.Diagnostics.HealthChecks;
using Moq;
using Microsoft.Extensions.Options;

using Xunit;

namespace InsuranceSite.BackEnd.InfrastructureTest.HealthCheckers
{
    public class ElasticsearchHealthCheckTests
    {
        private readonly StubHttpMessageHandler _stub = new();

        private ElasticsearchHealthCheck CreateCheck(string uri)
        {
            var factory = new Mock<IHttpClientFactory>();
            factory.Setup(f => f.CreateClient("elasticsearch-health")).Returns(new HttpClient(_stub));
            return new ElasticsearchHealthCheck(factory.Object, Options.Create(new ElasticsearchOptions { Uri = uri }));
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("not a uri")]
        public async Task CheckHealth_InvalidUri_ReturnsDegraded(string? uri)
        {
            var check = CreateCheck(uri!);

            var result = await check.CheckHealthAsync(new HealthCheckContext(), CancellationToken.None);

            Assert.Equal(HealthStatus.Degraded, result.Status);
            Assert.Contains("URI", result.Description);
        }

        [Fact]
        public async Task CheckHealth_GreenCluster_ReturnsHealthy()
        {
            _stub.Response = JsonResponse("""{"status":"green"}""");
            var check = CreateCheck("https://es.unit.test");

            var result = await check.CheckHealthAsync(new HealthCheckContext(), CancellationToken.None);

            Assert.Equal(HealthStatus.Healthy, result.Status);
        }

        [Fact]
        public async Task CheckHealth_YellowCluster_ReturnsDegraded()
        {
            _stub.Response = JsonResponse("""{"status":"yellow"}""");
            var check = CreateCheck("https://es.unit.test");

            var result = await check.CheckHealthAsync(new HealthCheckContext(), CancellationToken.None);

            Assert.Equal(HealthStatus.Degraded, result.Status);
        }

        [Fact]
        public async Task CheckHealth_RedCluster_ReturnsUnhealthy()
        {
            _stub.Response = JsonResponse("""{"status":"red"}""");
            var check = CreateCheck("https://es.unit.test");

            var result = await check.CheckHealthAsync(new HealthCheckContext(), CancellationToken.None);

            Assert.Equal(HealthStatus.Unhealthy, result.Status);
        }

        [Fact]
        public async Task CheckHealth_NonSuccessStatus_ReturnsDegraded()
        {
            _stub.Response = new HttpResponseMessage(HttpStatusCode.ServiceUnavailable);
            var check = CreateCheck("https://es.unit.test");

            var result = await check.CheckHealthAsync(new HealthCheckContext(), CancellationToken.None);

            Assert.Equal(HealthStatus.Degraded, result.Status);
        }

        private static HttpResponseMessage JsonResponse(string json) =>
            new(HttpStatusCode.OK)
            {
                Content = new StringContent(json, System.Text.Encoding.UTF8, "application/json")
            };

        private sealed class StubHttpMessageHandler : HttpMessageHandler
        {
            public HttpResponseMessage Response { get; set; } = new(HttpStatusCode.OK);

            protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
                => Task.FromResult(Response);
        }
    }
}
