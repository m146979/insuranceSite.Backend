using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Options;

namespace InsuranceSite.BackEnd.Infrastructure.HealthChecks
{
    public class ElasticsearchOptions
    {
        public string Uri { get; set; } = "http://localhost:9200";
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public int TimeoutSeconds { get; set; } = 5;
    }

    public class ElasticsearchHealthCheck : IHealthCheck
    {
        private readonly HttpClient _httpClient;
        private readonly ElasticsearchOptions _options;

        public ElasticsearchHealthCheck(IHttpClientFactory httpClientFactory, IOptions<ElasticsearchOptions> options)
        {
            ArgumentNullException.ThrowIfNull(httpClientFactory);
            ArgumentNullException.ThrowIfNull(options);
            _httpClient = httpClientFactory.CreateClient("elasticsearch-health");
            _options = options.Value;

            if (!string.IsNullOrEmpty(_options.Username) && !string.IsNullOrEmpty(_options.Password))
            {
                var credentials = Convert.ToBase64String(System.Text.Encoding.ASCII.GetBytes($"{_options.Username}:{_options.Password}"));
                _httpClient.DefaultRequestHeaders.Authorization =
                    new System.Net.Http.Headers.AuthenticationHeaderValue("Basic", credentials);
            }

            _httpClient.Timeout = TimeSpan.FromSeconds(_options.TimeoutSeconds);
        }

        public async Task<HealthCheckResult> CheckHealthAsync(
            HealthCheckContext context, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(_options.Uri) ||
                !Uri.TryCreate(_options.Uri, UriKind.Absolute, out _))
            {
                return HealthCheckResult.Degraded("Elasticsearch URI is not configured (ElasticConfiguration:Uri is missing or invalid).");
            }

            try
            {
                using var response = await _httpClient.GetAsync($"{_options.Uri.TrimEnd('/')}/_cluster/health", cancellationToken).ConfigureAwait(false);

                if (!response.IsSuccessStatusCode)
                {
                    return HealthCheckResult.Degraded($"Elasticsearch responded with {response.StatusCode}");
                }

                var content = await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);

                // Optional: Parse JSON to determine status
                if (content.Contains("\"status\":\"red\"", StringComparison.OrdinalIgnoreCase))
                    return HealthCheckResult.Unhealthy("Elasticsearch cluster status: RED");
                if (content.Contains("\"status\":\"yellow\"", StringComparison.OrdinalIgnoreCase))
                    return HealthCheckResult.Degraded("Elasticsearch cluster status: YELLOW");

                return HealthCheckResult.Healthy("Elasticsearch cluster status: GREEN");
            }
            catch (TaskCanceledException ex)
            {
                return HealthCheckResult.Degraded($"Timeout checking Elasticsearch health: {ex.Message}");
            }
            catch (Exception ex)
            {
                return HealthCheckResult.Unhealthy($"Elasticsearch health check failed: {ex.Message}", ex);
            }
        }
    }

}