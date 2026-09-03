using System.Net;

using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;

using Xunit;

namespace InsuranceSite.BackEnd.ApiTest.Infrastructure
{
    /// <summary>
    /// Boots the real application host (Program) in Development + MockMode so the
    /// full middleware/DI/controller pipeline is exercised without external services.
    /// </summary>
    public sealed class AppFactory : WebApplicationFactory<Program>
    {
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            // Force Development so MockMode is permitted and Swagger/diagnostics are mapped.
            builder.UseEnvironment(Environments.Development);

            // Overlay test settings: enable in-memory MockMode and disable external health checks.
            builder.ConfigureAppConfiguration((_, config) =>
            {
                var testSettings = new System.Collections.Generic.Dictionary<string, string?>
                {
                    ["MockMode:Enabled"] = "true",
                    ["MockMode:MockApiManagerOnly"] = "false",
                    ["HealthChecks:SqlServer:Enabled"] = "false",
                    ["HealthChecks:Elasticsearch:Enabled"] = "false",
                    ["ElasticConfiguration:Uri"] = "",
                    ["Security:ExposeDiagnostics"] = "true",
                    // Test-only signing key so MockMode token issuing/validation works in-memory.
                    ["JwtSettings:Secret"] = "xfPkIXQsypos6PFshnVHlL+bSZrkEePQ1pigBvGMcfg=",
                };
                config.AddInMemoryCollection(testSettings);
            });
        }
    }
}
