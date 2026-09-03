using InsuranceSite.BackEnd.Extensions;
using InsuranceSite.BackEnd.Filters;
using InsuranceSite.BackEnd.Middlewares;
using InsuranceSite.BackEnd.Services.Templates;
using InsuranceSite.BackEnd.WebAPI.Middlewares;
using Asp.Versioning;
using InsuranceSite.BackEnd.Common.Messages;
using InsuranceSite.BackEnd.Common.Utilities.Web;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.OpenApi.Models;
using Serilog;
using Serilog.Events;
using Serilog.Sinks.Elasticsearch;
using System.Diagnostics;
using System.Globalization;

using System.Reflection;
using System.Text;
using System.Text.Json;
using System.Threading.RateLimiting;

var builder = WebApplication.CreateBuilder(args);

builder.WebHost.UseKestrel(options =>
{
    options.AddServerHeader = false;
});
var configuration = builder.Configuration;
var environment = builder.Environment;
var mockModeEnabled = configuration.GetValue<bool>("MockMode:Enabled");
var mockApiManagerOnly = configuration.GetValue<bool>("MockMode:MockApiManagerOnly");

if (mockModeEnabled && !builder.Environment.IsDevelopment())
{
    Log.Fatal("MockMode:Enabled=true is only allowed in Development. Refusing to start in {Environment}.",
        builder.Environment.EnvironmentName);
    throw new InvalidOperationException(
        "MockMode must not be enabled outside Development: it disables authentication, CSRF and permission checks.");
}

Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .Enrich.FromLogContext()
    .WriteTo.Console()
    .WriteTo.File(
        path: "Log/log.txt",
        rollingInterval: RollingInterval.Day,
        retainedFileCountLimit: 30,
        fileSizeLimitBytes: 524288000,
        rollOnFileSizeLimit: true,
        shared: true)
    .CreateBootstrapLogger();

var appName = Assembly.GetExecutingAssembly().GetName().Name ?? "InsuranceSite.BackEnd";
var elasticUri = configuration["ElasticConfiguration:Uri"];
var enableElasticsearchLogging =
    false;

var indexFormat =
    $"{appName.ToUpperInvariant().Replace(".", "-", StringComparison.Ordinal)}-" +
    $"{(environment.EnvironmentName ?? "Development").ToUpperInvariant().Replace(".", "-", StringComparison.Ordinal)}-" +
    $"{DateTime.UtcNow:yyyy-MM}";

builder.Host.UseSerilog((context, services, loggerConfiguration) =>
{
    var isDevelopment = context.HostingEnvironment.IsDevelopment();

    loggerConfiguration
        .ReadFrom.Services(services)
        .MinimumLevel.Is(LogEventLevel.Information)
        .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
        .MinimumLevel.Override("System", LogEventLevel.Warning)
        .MinimumLevel.Override("Microsoft.AspNetCore", LogEventLevel.Warning)
        .Enrich.FromLogContext()
        .Enrich.WithMachineName()
        .Enrich.WithThreadId()
        .Enrich.With(new InsuranceSite.BackEnd.Infrastructure.Logging.ApiRequestEnricher(appName, environment.EnvironmentName ?? "Development"))
        .WriteTo.Console(restrictedToMinimumLevel: LogEventLevel.Information)
        .WriteTo.File(
            path: "Log/log.txt",
            rollingInterval: RollingInterval.Day,
            retainedFileCountLimit: isDevelopment ? 3 : 30,
            fileSizeLimitBytes: isDevelopment ? 10_485_760 : 524_288_000,
            rollOnFileSizeLimit: true,
            shared: true);

    if (enableElasticsearchLogging)
    {
        try
        {
            loggerConfiguration.WriteTo.Elasticsearch(new ElasticsearchSinkOptions(new Uri(elasticUri!))
            {
                AutoRegisterTemplate = true,
                AutoRegisterTemplateVersion = AutoRegisterTemplateVersion.ESv7,
                IndexFormat = indexFormat,
                DetectElasticsearchVersion = true,
                InlineFields = true,
                NumberOfShards = isDevelopment ? 1 : 2,
                NumberOfReplicas = isDevelopment ? 0 : 1,
                EmitEventFailure = EmitEventFailureHandling.WriteToSelfLog,
                BatchPostingLimit = isDevelopment ? 20 : 50,
                BufferBaseFilename = "Log/elastic-buffer",
                BufferFileSizeLimitBytes = isDevelopment ? 5_242_880 : 52_428_800,
                BufferLogShippingInterval = TimeSpan.FromSeconds(isDevelopment ? 30 : 5),
                RegisterTemplateFailure = RegisterTemplateRecovery.FailSink,
                ModifyConnectionSettings = cs => cs
                    .RequestTimeout(TimeSpan.FromSeconds(5))
                    .ConnectionLimit(isDevelopment ? 2 : 10)
            });

            Log.Information("Elasticsearch logging enabled for {ElasticUri}", elasticUri);
        }
        catch (Exception ex)
        {
            Log.Warning("Elasticsearch logging setup failed: {Message}", ex.Message);
        }
    }
    else
    {
        Log.Information("Elasticsearch logging disabled (ElasticConfiguration:Uri is empty)");
    }
});

builder.Services.AddSingleton<IUserAgentParser, DefaultUserAgentParser>();
builder.Services.AddSingleton<ITokenExtractor>(sp => new JwtTokenExtractor(sp.GetRequiredService<IConfiguration>()));

builder.Services.AddSingleton<InsuranceSite.BackEnd.Common.Utilities.Web.IRequestBodyReader, InsuranceSite.BackEnd.Common.Utilities.Web.ApiRequestBodyReader>();

builder.Services.AddScoped<CorpIdValidationMiddleware>();
builder.Services.AddScoped<JwtMiddleware>();

var dataProtectionKeysPath = configuration["DataProtection:KeysPath"];
if (!string.IsNullOrWhiteSpace(dataProtectionKeysPath))
{
    builder.Services.AddDataProtection()
        .PersistKeysToFileSystem(new DirectoryInfo(dataProtectionKeysPath))
        .SetApplicationName(appName);
}
else
{
    builder.Services.AddDataProtection()
        .SetApplicationName(appName);
}

builder.Services.AddInfrastructureServices(configuration);
builder.Services.AddApplicationServices();
builder.Services.AddPeresentationServices(configuration, builder.Environment);
builder.Services.AddCustomHealthChecks(configuration);
builder.Services.AddAppTokenService();

if (mockModeEnabled)
{
    Log.Information("MockMode is ENABLED â€” using in-memory database and mocked external APIs");
}
else if (mockApiManagerOnly)
{
    Log.Information("MockMode MockApiManagerOnly â€” real SQL/Elastic, mocked ApiManager external API calls");
}

builder.Services.AddApiVersioning(options =>
{
    options.DefaultApiVersion = new ApiVersion(1, 0);
    options.ReportApiVersions = true;
    options.AssumeDefaultVersionWhenUnspecified = true;
    options.ApiVersionReader = ApiVersionReader.Combine(
        new UrlSegmentApiVersionReader(),
        new HeaderApiVersionReader("X-Api-Version"));
}).AddApiExplorer(options =>
{
    options.GroupNameFormat = "'v'V";
    options.SubstituteApiVersionInUrl = true;
});

builder.Services.AddControllersWithViews(options =>
{
    options.Filters.Add<ModelStateValidationAttribute>();
    options.Filters.Add<CustomExceptionAttribute>();
    options.Filters.Add<ValidateAntiForgeryForStateChangingRequestsAttribute>();
})
.AddJsonOptions(options =>
{
    options.JsonSerializerOptions.PropertyNameCaseInsensitive = true;
    options.JsonSerializerOptions.Converters.Add(new UtcDateTimeConverter());
});

var cookieDomain = configuration["Authentication:CookieDomain"];

builder.Services.AddAntiforgery(options =>
{
    options.HeaderName = "X-XSRF-TOKEN";
    options.Cookie.Name = "XSRF-COOKIE";
    options.Cookie.HttpOnly = true;
    options.Cookie.SecurePolicy = environment.IsDevelopment() ? CookieSecurePolicy.SameAsRequest : CookieSecurePolicy.Always;
    options.Cookie.SameSite = environment.IsDevelopment() ? SameSiteMode.Lax : SameSiteMode.None;
    options.Cookie.Path = "/";
    options.Cookie.IsEssential = true;

    if (!string.IsNullOrWhiteSpace(cookieDomain))
        options.Cookie.Domain = cookieDomain;
});

// Antiforgery is registered explicitly in DependencyInjection; enforce HTTP-friendly cookies for local/mock runs.
builder.Services.PostConfigure<AntiforgeryOptions>(options =>
{
    var allowInsecureCookies =
        environment.IsDevelopment() || configuration.GetValue<bool>("MockMode:Enabled");

    if (!allowInsecureCookies)
    {
        return;
    }

    options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
    options.Cookie.SameSite = SameSiteMode.Lax;
});

builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "API Documentation", Version = "v1.0" });

    c.CustomSchemaIds(type => type.FullName?.Replace("+", ".", StringComparison.Ordinal));

    c.AddSecurityDefinition("CookieAuth", new OpenApiSecurityScheme
    {
        In = ParameterLocation.Cookie,
        Description = "JWT Token stored in cookie",
        Name = "__Host-JwtToken",
        Type = SecuritySchemeType.ApiKey
    });

    c.AddSecurityDefinition("CSRF", new OpenApiSecurityScheme
    {
        In = ParameterLocation.Header,
        Description = "CSRF Token required for state-changing requests",
        Name = "X-XSRF-TOKEN",
        Type = SecuritySchemeType.ApiKey
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme { Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "CookieAuth" } },
            Array.Empty<string>()
        },
        {
            new OpenApiSecurityScheme { Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "CSRF" } },
            Array.Empty<string>()
        }
    });
});

var frontendCors = "frontendCors";

builder.Services.AddCors(cors =>
{
    var originStr = configuration["Origins:Urls"];
    var originList = string.IsNullOrWhiteSpace(originStr)
        ? []
        : originStr.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(x => x.Trim()).ToList();

    cors.AddPolicy(frontendCors, policy =>
    {
        if (originList.Count > 0)
        {
            policy.WithOrigins(originList.ToArray())
                  .AllowAnyMethod()
                  .AllowAnyHeader()
                  .AllowCredentials()
                  .SetIsOriginAllowedToAllowWildcardSubdomains();
        }
    });
});

builder.Services.AddRateLimiter(options =>
{
    options.OnRejected = async (context, token) =>
    {
        if (context.Lease.TryGetMetadata(MetadataName.RetryAfter, out var retryAfter))
            context.HttpContext.Response.Headers.RetryAfter = ((int)retryAfter.TotalSeconds).ToString(CultureInfo.InvariantCulture);

        context.HttpContext.Response.ContentType = "application/json; charset=utf-8";
        context.HttpContext.Response.StatusCode = StatusCodes.Status429TooManyRequests;

        var payload = new
        {
            title = "Ø¯Ø±Ø®ÙˆØ§Ø³Øª Ø¨ÛŒØ´ Ø§Ø² Ø­Ø¯ Ù…Ø¬Ø§Ø²",
            status = StatusCodes.Status429TooManyRequests,
            error = CommonMessages.TooManyRequestsRejection,
            correlationId = context.HttpContext.TraceIdentifier
        };

        await context.HttpContext.Response.WriteAsync(JsonSerializer.Serialize(payload), token).ConfigureAwait(false);
    };

    var authPermitLimit = builder.Environment.IsDevelopment() || mockModeEnabled ? 500 : 10;
    options.AddPolicy("auth", httpContext =>
    {
        var ipAddress = ClientIpResolver.ResolveString(httpContext);

        return RateLimitPartition.GetFixedWindowLimiter(
            partitionKey: ipAddress,
            factory: _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = authPermitLimit,
                Window = TimeSpan.FromMinutes(10),
                QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
                QueueLimit = 0
            });
    });

    options.AddPolicy("otp-send-by-ip", httpContext =>
    {
        var ipAddress = ClientIpResolver.ResolveString(httpContext);

        return RateLimitPartition.GetFixedWindowLimiter(
            partitionKey: ipAddress,
            factory: _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 1,
                Window = TimeSpan.FromSeconds(90),
                QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
                QueueLimit = 0
            });
    });

    options.AddPolicy("otp-verify", httpContext =>
    {
        // Partition per target user (extracted from the JSON body) instead of globally,
        // so one attacker cannot exhaust the quota for every user and brute force is
        // throttled per account. Falls back to the resolved client IP for unparseable bodies.
        var partitionKey = ResolveOtpVerifyPartitionKey(httpContext);

        return RateLimitPartition.GetFixedWindowLimiter(
            partitionKey: partitionKey,
            factory: _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 10,
                Window = TimeSpan.FromMinutes(10),
                QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
                QueueLimit = 0
            });
    });

    options.AddPolicy("password-change", httpContext =>
    {
        var ipAddress = ClientIpResolver.ResolveString(httpContext);

        return RateLimitPartition.GetFixedWindowLimiter(
            partitionKey: ipAddress,
            factory: _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 5,
                Window = TimeSpan.FromMinutes(10),
                QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
                QueueLimit = 0
            });
    });
});

static string ResolveOtpVerifyPartitionKey(HttpContext httpContext)
{
    try
    {
        var method = httpContext.Request.Method;
        if ((method == HttpMethods.Post || method == HttpMethods.Put) &&
            httpContext.Request.ContentType?.StartsWith("application/json", StringComparison.OrdinalIgnoreCase) == true)
        {
            httpContext.Request.EnableBuffering();

            using var reader = new StreamReader(
                httpContext.Request.Body,
                Encoding.UTF8,
                detectEncodingFromByteOrderMarks: false,
                bufferSize: 1024,
                leaveOpen: true);

            var body = reader.ReadToEnd();
            httpContext.Request.Body.Position = 0;

            if (!string.IsNullOrWhiteSpace(body))
            {
                using var document = JsonDocument.Parse(body);
                var root = document.RootElement;
                if (root.ValueKind == JsonValueKind.Object)
                {
                    var identity = ExtractOtpIdentity(root);
                    if (!string.IsNullOrWhiteSpace(identity))
                        return $"user:{identity.ToUpperInvariant()}";
                }
            }
        }
    }
    catch
    {
        // Unparseable body â€” fall through to IP-based partitioning.
    }

    return $"ip:{ClientIpResolver.ResolveString(httpContext)}";
}

static string? ExtractOtpIdentity(JsonElement root)
{
    // /api/auth/verifyOtp sends flat identity fields (nationalCode / nationalId / fidaCode / ...).
    var identityKeys = new[] { "nationalCode", "nationalId", "fidaCode", "mobile", "passportNumber", "personComputerCode" };

    foreach (var key in identityKeys)
    {
        if (root.TryGetProperty(key, out var value) && value.ValueKind == JsonValueKind.String)
        {
            var text = value.GetString();
            if (!string.IsNullOrWhiteSpace(text))
                return text;
        }
    }

    // UserController PUT {username} sends a top-level "userName".
    if (root.TryGetProperty("userName", out var userName) && userName.ValueKind == JsonValueKind.String)
    {
        var text = userName.GetString();
        if (!string.IsNullOrWhiteSpace(text))
            return text;
    }

    return null;
}

CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;
CultureInfo.DefaultThreadCurrentUICulture = CultureInfo.InvariantCulture;

var app = builder.Build();

var forwardedHeaderOptions = new ForwardedHeadersOptions
{
    ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto
};

// Only trust X-Forwarded-* headers when the direct peer is a listed reverse proxy.
// Default (empty list) = headers are ignored, so clients cannot spoof their IP.
var knownProxies = configuration.GetSection("Security:KnownProxies").Get<string[]>();
if (knownProxies == null || knownProxies.Length == 0)
{
    var csv = configuration["Security:KnownProxies"];
    if (!string.IsNullOrWhiteSpace(csv))
        knownProxies = csv.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
}

if (knownProxies != null)
{
    foreach (var proxy in knownProxies)
    {
        foreach (var candidate in proxy.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
        {
            if (System.Net.IPAddress.TryParse(candidate, out var proxyIp))
                forwardedHeaderOptions.KnownProxies.Add(proxyIp);
        }
    }
}

ClientIpResolver.Initialize(knownProxies);

app.UseForwardedHeaders(forwardedHeaderOptions);

if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
    app.UseHsts();
    app.Use(async (context, next) =>
    {
        context.Response.Headers.XContentTypeOptions = "nosniff";
        context.Response.Headers.XFrameOptions = "DENY";
        context.Response.Headers.XXSSProtection = "1; mode=block";
        context.Response.Headers["Referrer-Policy"] = "strict-origin-when-cross-origin";
        context.Response.Headers["Permissions-Policy"] = "geolocation=(), microphone=(), camera=()";
        context.Response.Headers.StrictTransportSecurity = "max-age=31536000; includeSubDomains";
        await next().ConfigureAwait(false);
    });
}

app.UseRouting();
app.UseCors(frontendCors);
app.UseRateLimiter();


app.UseExceptionHandlingMiddleware();
app.UseStatusCodePages();

app.UseMiddleware<CsrfTokenMiddleware>();

app.UseAuthentication();
app.UseAuthorization();

app.UseMiddleware<JwtMiddleware>();
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c => { c.SwaggerEndpoint("/swagger/v1/swagger.json", "API V1.0"); });
}

var enableElasticsearchHealthCheck = configuration.GetValue<bool>("HealthChecks:Elasticsearch:Enabled", false);
var enableSqlServerHealthCheck = configuration.GetValue<bool>("HealthChecks:SqlServer:Enabled", true);

// Diagnostics endpoints (/webserver, /health/detailed) and verbose /status fields
// are only exposed in Development unless explicitly enabled via Security:ExposeDiagnostics.
var exposeDiagnostics = environment.IsDevelopment() || configuration.GetValue<bool>("Security:ExposeDiagnostics");

if (exposeDiagnostics)
{
    app.MapGet("/webserver", async (StatusPageService statusPageService) =>
    {
        var html = await statusPageService.GetStatusPageHtmlAsync().ConfigureAwait(false);
        return Results.Text(html, "text/html");
    });

    app.MapHealthChecks("/health/detailed", new HealthCheckOptions
    {
        ResponseWriter = async (context, report) =>
        {
            context.Response.ContentType = "application/json";

            var response = new
            {
                status = report.Status.ToString(),
                checks = report.Entries.Select(x => new
                {
                    name = x.Key,
                    status = x.Value.Status.ToString(),
                    exception = x.Value.Exception?.Message,
                    duration = x.Value.Duration.ToString()
                }),
                totalDuration = report.TotalDuration.ToString(),
                configuration = new
                {
                    sqlServerHealthCheck = enableSqlServerHealthCheck,
                    elasticsearchHealthCheck = enableElasticsearchHealthCheck,
                    elasticsearchLogging = enableElasticsearchLogging
                }
            };

            await context.Response.WriteAsync(JsonSerializer.Serialize(response)).ConfigureAwait(false);
        }
    });
}

app.UseHealthChecks();

app.MapGet("/status", async (HttpContext context) =>
{
    object response;

    if (exposeDiagnostics)
    {
        response = new
        {
            timestamp = DateTime.UtcNow,
            version = Assembly.GetExecutingAssembly().GetName().Version?.ToString(),
            environment = app.Environment.EnvironmentName,
            machineName = Environment.MachineName,
            uptime = DateTime.UtcNow - Process.GetCurrentProcess().StartTime,
            memory = new
            {
                workingSet = Environment.WorkingSet,
                gcTotalMemory = GC.GetTotalMemory(false)
            },
            healthChecks = new
            {
                sqlServerEnabled = enableSqlServerHealthCheck,
                elasticsearchEnabled = enableElasticsearchHealthCheck,
                elasticsearchLogging = enableElasticsearchLogging,
                elasticsearchUri = elasticUri
            },
            status = "Healthy"
        };
    }
    else
    {
        response = new
        {
            timestamp = DateTime.UtcNow,
            version = Assembly.GetExecutingAssembly().GetName().Version?.ToString(),
            environment = app.Environment.EnvironmentName,
            status = "Healthy"
        };
    }

    await context.Response.WriteAsJsonAsync(response).ConfigureAwait(false);
});

app.UseSecurityHeadersSanitizer();
app.UseMiddleware<CorpIdValidationMiddleware>();

app.MapControllers();

try
{
    await app.RunAsync();
}
finally
{
    await Log.CloseAndFlushAsync();
}

// Exposed so test projects can use WebApplicationFactory<Program> for integration tests.
public partial class Program
{
    protected Program()
    {
    }
}

