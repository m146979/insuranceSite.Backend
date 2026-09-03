using InsuranceSite.BackEnd.Infrastructure.HealthChecks;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using System.Net.Mime;
using System.Text.Json;
namespace InsuranceSite.BackEnd.Extensions
{
    public static class HealthCheckExtensions
    {
        private static readonly JsonSerializerOptions s_indentedOptions = new JsonSerializerOptions { WriteIndented = true };
        private static readonly string[] s_tags = new[] { "elasticsearch", "services" };

        public static IServiceCollection AddCustomHealthChecks(this IServiceCollection services,
            IConfiguration configuration)
        {
            var healthChecksBuilder = services.AddHealthChecks();

            var enableSqlServer = configuration.GetValue<bool>("HealthChecks:SqlServer:Enabled", true);
            if (enableSqlServer)
            {
                var connectionString = configuration.GetConnectionString("DefaultConnection");
                if (!string.IsNullOrEmpty(connectionString))
                {
                    healthChecksBuilder.AddSqlServer(
                    connectionString,
                    healthQuery: "SELECT 1;",
                    name: "sql-server",
                    failureStatus: HealthStatus.Degraded,
                    timeout: TimeSpan.FromSeconds(5));

                }
            }

            var enableElasticsearch = configuration.GetValue<bool>("HealthChecks:Elasticsearch:Enabled", false);
            var elasticsearchUri = configuration["ElasticConfiguration:Uri"];
            if (enableElasticsearch && Uri.TryCreate(elasticsearchUri, UriKind.Absolute, out _))
            {
                try
                {
                    ArgumentNullException.ThrowIfNull(configuration);
                    services.Configure<ElasticsearchOptions>(
                        configuration.GetSection("ElasticConfiguration"));

                    services.AddHttpClient("elasticsearch-health");

                    healthChecksBuilder.AddCheck<ElasticsearchHealthCheck>(
                        "elasticsearch",
                        failureStatus: HealthStatus.Degraded,
                        tags: s_tags);
                }
                catch (Exception)
                {
                    // در صورت خطا، health check اضافه نمی‌شود
                }
            }

            return services;
        }

        public static IApplicationBuilder UseHealthChecks(this IApplicationBuilder app)
        {
            app.UseHealthChecks("/health", new HealthCheckOptions
            {
                ResponseWriter = async (context, report) =>
                {
                    var result = new
                    {
                        overallStatus = report.Status.ToString(),
                        totalDurationMs = report.TotalDuration.TotalMilliseconds,
                        results = report.Entries.Select(e => new
                        {
                            e.Key,
                            status = e.Value.Status.ToString(),
                            durationMs = e.Value.Duration.TotalMilliseconds,
                            error = e.Value.Exception?.Message
                        })
                    };
                    context.Response.ContentType = "application/json";
                    await context.Response.WriteAsync(JsonSerializer.Serialize(result, s_indentedOptions)).ConfigureAwait(false);
                }
            });


            app.UseHealthChecks("/health/ready", new HealthCheckOptions
            {
                Predicate = check => check.Tags.Contains("services"),
                ResponseWriter = WriteHealthCheckResponse
            });

            app.UseHealthChecks("/health/live", new HealthCheckOptions
            {
                Predicate = _ => false,
                ResponseWriter = (context, report) =>
                {
                    var result = JsonSerializer.Serialize(new
                    {
                        status = "Healthy"
                    });

                    context.Response.ContentType = MediaTypeNames.Application.Json;
                    return context.Response.WriteAsync(result, context.RequestAborted);
                }
            });

            return app;
        }

        private static Task WriteHealthCheckResponse(HttpContext context, HealthReport report)
        {
            context.Response.ContentType = MediaTypeNames.Application.Json;

            var result = JsonSerializer.Serialize(new
            {
                status = report.Status.ToString(),
                totalDuration = report.TotalDuration.TotalMilliseconds,
                checks = report.Entries.Select(entry => new
                {
                    name = entry.Key,
                    status = entry.Value.Status.ToString(),
                    duration = entry.Value.Duration.TotalMilliseconds,
                    description = entry.Value.Description,
                    data = entry.Value.Data
                })
            });

            return context.Response.WriteAsync(result, context.RequestAborted);
        }
    }
}
