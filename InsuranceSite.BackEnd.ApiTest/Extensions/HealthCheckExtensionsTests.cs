using InsuranceSite.BackEnd.Extensions;

using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.HealthChecks;

using System.Text.Json;

using Xunit;

namespace InsuranceSite.BackEnd.ApiTest.Extensions
{
    public class HealthCheckExtensionsTests
    {
        private static IConfiguration CreateConfig(
            bool sqlEnabled = true,
            string? connectionString = "Server=test;Database=test;",
            bool elasticEnabled = false,
            string? elasticUri = null) =>
            new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["HealthChecks:SqlServer:Enabled"] = sqlEnabled ? "true" : "false",
                ["ConnectionStrings:DefaultConnection"] = connectionString,
                ["HealthChecks:Elasticsearch:Enabled"] = elasticEnabled ? "true" : "false",
                ["ElasticConfiguration:Uri"] = elasticUri
            }).Build();

        private static ServiceProvider BuildProvider(IConfiguration config)
        {
            var services = new ServiceCollection();
            services.AddLogging();
            services.AddCustomHealthChecks(config);
            return services.BuildServiceProvider();
        }

        private static async Task<IReadOnlyDictionary<string, HealthReportEntry>> RunChecksAsync(ServiceProvider provider)
        {
            var service = provider.GetRequiredService<HealthCheckService>();
            var report = await service.CheckHealthAsync(CancellationToken.None);
            return report.Entries;
        }

        [Fact]
        public async Task AddCustomHealthChecks_SqlEnabledWithConnectionString_RegistersSqlServerCheck()
        {
            using var provider = BuildProvider(CreateConfig());
            var entries = await RunChecksAsync(provider);

            Assert.Contains("sql-server", entries.Keys);
        }

        [Fact]
        public async Task AddCustomHealthChecks_SqlDisabled_NoSqlServerCheck()
        {
            using var provider = BuildProvider(CreateConfig(sqlEnabled: false));
            var entries = await RunChecksAsync(provider);

            Assert.DoesNotContain("sql-server", entries.Keys);
        }

        [Fact]
        public async Task AddCustomHealthChecks_SqlEnabledWithoutConnectionString_NoSqlServerCheck()
        {
            using var provider = BuildProvider(CreateConfig(connectionString: null));
            var entries = await RunChecksAsync(provider);

            Assert.DoesNotContain("sql-server", entries.Keys);
        }

        [Fact]
        public async Task AddCustomHealthChecks_ElasticEnabledWithValidUri_RegistersElasticsearchCheck()
        {
            using var provider = BuildProvider(CreateConfig(elasticEnabled: true, elasticUri: "http://localhost:9200"));
            var entries = await RunChecksAsync(provider);

            Assert.Contains("elasticsearch", entries.Keys);
        }

        [Fact]
        public async Task AddCustomHealthChecks_ElasticEnabledWithInvalidUri_NoElasticsearchCheck()
        {
            using var provider = BuildProvider(CreateConfig(elasticEnabled: true, elasticUri: "not-a-uri"));
            var entries = await RunChecksAsync(provider);

            Assert.DoesNotContain("elasticsearch", entries.Keys);
        }

        [Fact]
        public async Task AddCustomHealthChecks_ElasticDisabled_NoElasticsearchCheck()
        {
            using var provider = BuildProvider(CreateConfig(elasticEnabled: false, elasticUri: "http://localhost:9200"));
            var entries = await RunChecksAsync(provider);

            Assert.DoesNotContain("elasticsearch", entries.Keys);
        }

        private static async Task<string> InvokePipelineAsync(string path, IConfiguration config)
        {
            var provider = BuildProvider(config);
            var builder = new ApplicationBuilder(provider);
            builder.UseHealthChecks();
            var app = builder.Build();

            var context = new DefaultHttpContext();
            context.Request.Path = path;
            context.Response.Body = new MemoryStream();

            await app(context);

            context.Response.Body.Position = 0;
            using var reader = new StreamReader(context.Response.Body);
            return await reader.ReadToEndAsync();
        }

        [Fact]
        public async Task UseHealthChecks_LiveEndpoint_ReturnsHealthy()
        {
            var body = await InvokePipelineAsync("/health/live", CreateConfig(sqlEnabled: false));

            var json = JsonDocument.Parse(body).RootElement;
            Assert.Equal("Healthy", json.GetProperty("status").GetString());
        }

        [Fact]
        public async Task UseHealthChecks_MainEndpoint_WritesOverallStatusAndEntries()
        {
            var body = await InvokePipelineAsync("/health", CreateConfig(sqlEnabled: false));

            var json = JsonDocument.Parse(body).RootElement;
            Assert.False(string.IsNullOrEmpty(json.GetProperty("overallStatus").GetString()));
            Assert.Equal(JsonValueKind.Array, json.GetProperty("results").ValueKind);
        }

        [Fact]
        public async Task UseHealthChecks_ReadyEndpoint_WritesChecksArray()
        {
            var body = await InvokePipelineAsync("/health/ready", CreateConfig(sqlEnabled: false));

            var json = JsonDocument.Parse(body).RootElement;
            Assert.False(string.IsNullOrEmpty(json.GetProperty("status").GetString()));
            Assert.Equal(JsonValueKind.Array, json.GetProperty("checks").ValueKind);
        }
    }
}
