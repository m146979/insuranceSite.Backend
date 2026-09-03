using Microsoft.Extensions.Caching.Memory;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.InteropServices;

namespace InsuranceSite.BackEnd.Services.Templates
{
    internal sealed class StatusPageService
    {
        private readonly IConfiguration _configuration;
        private readonly IHostEnvironment _environment;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IMemoryCache _cache;

        private static readonly TimeSpan CacheDuration = TimeSpan.FromSeconds(30);
        private static readonly MemoryCacheEntryOptions StatusPageCacheOptions = new()
        {
            AbsoluteExpirationRelativeToNow = CacheDuration,
            Size = 5
        };

        public StatusPageService(
            IConfiguration configuration,
            IHostEnvironment environment,
            IHttpContextAccessor httpContextAccessor,
            IMemoryCache cache)
        {
            _configuration = configuration;
            _environment = environment;
            _httpContextAccessor = httpContextAccessor;
            _cache = cache;
        }

        public async Task<string> GetStatusPageHtmlAsync()
        {
            if (_cache.TryGetValue("EnhancedStatusPageHtml", out string? cachedHtml))
                return cachedHtml!;

            var enableSqlServer = _configuration.GetValue("HealthChecks:SqlServer:Enabled", true);
            var enableElastic = _configuration.GetValue("HealthChecks:Elasticsearch:Enabled", false);
            var basePath = GetBasePath();
            var assembly = Assembly.GetExecutingAssembly().GetName();
            var uptime = DateTime.UtcNow - Process.GetCurrentProcess().StartTime.ToUniversalTime();

            var version = assembly.Version?.ToString() ?? "Unknown";
            var framework = RuntimeInformation.FrameworkDescription;
            var machine = Environment.MachineName;
            var os = RuntimeInformation.OSDescription;
            var memory = GC.GetTotalMemory(false) / 1024 / 1024;

            string html = StatusPageTemplate
                .Replace("{SqlServerStatus}", enableSqlServer ? "🟢 Running" : "🔴 Disabled")
                .Replace("{ElasticStatus}", enableElastic ? "🟢 Running" : "🟡 Disabled")
                .Replace("{Environment}", _environment.EnvironmentName)
                .Replace("{Version}", version)
                .Replace("{Machine}", machine)
                .Replace("{OS}", os)
                .Replace("{Framework}", framework)
                .Replace("{Memory}", $"{memory:N0} MB")
                .Replace("{Uptime}", $"{uptime:dd\\.hh\\:mm\\:ss}")
                .Replace("{BasePath}", basePath);

            _cache.Set("EnhancedStatusPageHtml", html, StatusPageCacheOptions);
            return await Task.FromResult(html).ConfigureAwait(false);
        }

        private string GetBasePath()
        {
            var ctx = _httpContextAccessor.HttpContext;
            if (ctx?.Request != null)
            {
                if (ctx.Request.Headers.TryGetValue("X-Forwarded-Prefix", out var prefixValues))
                {
                    var prefix = prefixValues.FirstOrDefault();
                    if (!string.IsNullOrWhiteSpace(prefix))
                        return prefix.TrimEnd('/');
                }

                return ctx.Request.PathBase.HasValue ? ctx.Request.PathBase.Value : "";
            }
            return _environment.IsDevelopment() ? "" : "/apiinsighthub";
        }

        private const string StatusPageTemplate = @"
<!DOCTYPE html>
<html lang='en'>
<head>
<meta charset='UTF-8'/>
<meta name='viewport' content='width=device-width, initial-scale=1.0'/>
<title>API InsightHub – Health Dashboard</title>
<style>
body {
  font-family: 'Inter', system-ui, sans-serif;
  background: radial-gradient(circle at top left, #141E30, #243B55);
  color: #f0f0f0; margin: 0; padding: 2rem;
}
h1, h2 { text-align: center; }
.container {
  max-width: 1000px; margin: auto;
  backdrop-filter: blur(16px);
  background: rgba(255,255,255,0.05);
  border-radius: 16px; padding: 2rem;
  box-shadow: 0 8px 32px rgba(0,0,0,0.3);
}
.metric-grid {
  display: grid;
  grid-template-columns: repeat(auto-fit, minmax(240px, 1fr));
  gap: 1rem; margin-top: 2rem;
}
.metric {
  padding: 1rem;
  border-radius: 12px;
  background: rgba(255,255,255,0.08);
  text-align: center;
  transition: transform .2s, background .3s;
}
.metric:hover { transform: translateY(-4px); background: rgba(0,128,255,0.2); }
h3 { margin-bottom: .5rem; font-weight: 600; color: #6cf; }
.status { font-size: 1.1rem; }
.footer {
  text-align: center; margin-top: 3rem; font-size: 0.9rem;
  color: #aaa;
}
.pulse {
  display: inline-block;
  width: 10px; height: 10px; border-radius: 50%;
  background: #4ade80; margin-left: 8px;
  box-shadow: 0 0 10px #4ade80a0;
  animation: pulse 1.5s infinite ease-in-out;
}
@keyframes pulse {
  from { transform: scale(1); opacity: 1; }
  50% { transform: scale(1.3); opacity: 0.6; }
  to { transform: scale(1); opacity: 1; }
}
</style></head>
<body>
<h1>🚀 InsuranceSite.BackEnd Status Panel</h1>
<p style='text-align:center;font-size:1rem;color:#9ca3af;'>Real-time service and system insight</p>
<div class='container'>
  <div class='metric-grid'>
    <div class='metric'><h3>SQL Server</h3><div class='status'>{SqlServerStatus}</div></div>
    <div class='metric'><h3>Elasticsearch</h3><div class='status'>{ElasticStatus}</div></div>
    <div class='metric'><h3>Memory Usage</h3><div class='status'>{Memory}</div></div>
    <div class='metric'><h3>Uptime</h3><div class='status'>{Uptime}</div></div>
  </div>
  <hr style='margin:2rem 0;border:1px solid rgba(255,255,255,0.1)'/>
  <div class='metric-grid'>
    <div class='metric'><h3>Environment</h3><div class='status'>{Environment}</div></div>
    <div class='metric'><h3>Version</h3><div class='status'>{Version}</div></div>
    <div class='metric'><h3>Machine</h3><div class='status'>{Machine}</div></div>
    <div class='metric'><h3>Framework</h3><div class='status'>{Framework}</div></div>
    <div class='metric'><h3>OS</h3><div class='status'>{OS}</div></div>
  </div>
</div>
<div class='footer'>
  &copy; 2025 InsuranceSite.BackEnd – Updated every 30s<span class='pulse'></span>
</div>
</body>
</html>";
    }
}

