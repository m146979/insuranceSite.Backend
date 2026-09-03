using InsuranceSite.BackEnd.Middlewares;
using InsuranceSite.BackEnd.Services;
using InsuranceSite.BackEnd.Services.Templates;
using InsuranceSite.BackEnd.Validators;
using InsuranceSite.BackEnd.Services.Authentication;
using InsuranceSite.BackEnd.Application.Services;
using InsuranceSite.BackEnd.Services.Fiscal;
using InsuranceSite.BackEnd.Services.Captcha;
using InsuranceSite.BackEnd.Application.Services.Authentication;
using InsuranceSite.BackEnd.Application.Services.Authentication.Interfaces;
using InsuranceSite.BackEnd.Infrastructure.Services.Authentication;
using Mapster;
using MapsterMapper;
using InsuranceSite.BackEnd.WebAPI.Middlewares;
using AspNetCoreRateLimit;
using FluentValidation;

using System.Linq;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;

namespace Microsoft.Extensions.DependencyInjection
{
    internal static partial class ServiceRegistration
    {
        private static readonly object s_mapsterScanLock = new();
        private static bool s_mapsterScanned;

        public static IServiceCollection AddPeresentationServices(
            this IServiceCollection services,
            IConfiguration configuration,
            IWebHostEnvironment environment)
        {
            #region fluentValidations
            services.AddValidatorsFromAssemblyContaining<CorpIdValidator>(ServiceLifetime.Scoped);
            #endregion fluentValidations

            services.AddHttpContextAccessor();
            services.AddMediatR(cfg =>
            {
                cfg.RegisterServicesFromAssembly(typeof(InsuranceSite.BackEnd.Application.Common.IMediatorRegisteryFlag).Assembly);
                cfg.RegisterServicesFromAssembly(typeof(InsuranceSite.BackEnd.Infrastructure.Common.IMediatorRegisteryFlag).Assembly);
            });
            services.AddHttpClient();
            services.AddScoped<IBaseInfoServices, BaseInfoServices>();
            services.AddScoped<IPreAuthCountAggregationService, PreAuthCountAggregationService>();
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<ICustomerPoliciesInquiryService, CustomerPoliciesInquiryService>();
            services.AddScoped<IBimegozarCodeService, BimegozarCodeService>();
            services.AddScoped<IPremiumInstallmentService, PremiumInstallmentService>();
            services.AddScoped<IPolicyDebtorNoticeReportService, PolicyDebtorNoticeReportService>();
            services.AddSingleton<CaptchaChallengeStore>();
            services.AddSingleton<CaptchaSvgGenerator>();
            services.AddScoped<IHealthCareFacilityUserService, HealthCareFacilityUserService>();

            var apiInsightAssemblies = AppDomain.CurrentDomain.GetAssemblies()
                .Where(a => a.FullName != null && a.FullName.StartsWith("InsuranceSite.BackEnd", StringComparison.OrdinalIgnoreCase))
                .ToArray();

            // Mapster's GlobalSettings cannot be scanned again once compiled (it throws
            // "TypeAdapter.Adapt was already called"). Guard the scan so repeated host boots
            // (e.g. WebApplicationFactory-based integration tests) are safe: the profiles of
            // the same assemblies are already registered in-process.
            if (!s_mapsterScanned)
            {
                lock (s_mapsterScanLock)
                {
                    if (!s_mapsterScanned)
                    {
                        var mapsterConfig = TypeAdapterConfig.GlobalSettings;
                        mapsterConfig.Scan(apiInsightAssemblies);
                        services.AddSingleton(mapsterConfig);
                        s_mapsterScanned = true;
                    }
                }
            }

            if (!services.Any(d => d.ServiceType == typeof(TypeAdapterConfig)))
            {
                services.AddSingleton(TypeAdapterConfig.GlobalSettings);
            }
            services.AddScoped<IMapper, ServiceMapper>();

            services.AddScoped<ICorpIdValidationService, CorpIdValidationService>();
            services.AddScoped<StatusPageService>();
            services.AddScoped<ILoginService, LoginService>();
            services.AddScoped<ITokenService, TokenService>();
            services.AddScoped<IAuthHeadersAccessor, RequestHeaderContext>();
            services.AddScoped<RequestHeaderContext>();
            services.AddScoped<ICurrentUserService, CurrentUserService>();
            services.AddScoped<JwtMiddleware>();
            services.AddScoped<CorpIdValidationMiddleware>();

            services.AddScoped<IVerificationTokenService, VerificationTokenService>();


            #region captchaConfigs
            // NOTE: DNTCaptcha was removed. Antiforgery is registered explicitly here.
            // (Previously DNTCaptcha.Core's AddDNTCaptcha registered antiforgery as a side-effect.)
            services.AddAntiforgery(options =>
            {
                var allowInsecureCookies =
                    environment.IsDevelopment() || configuration.GetValue<bool>("MockMode:Enabled");
                options.Cookie.SecurePolicy = allowInsecureCookies
                    ? CookieSecurePolicy.SameAsRequest
                    : CookieSecurePolicy.Always;
                options.Cookie.SameSite = SameSiteMode.Lax;
            });
            #endregion CaptchaConfigs

            #region RateLimitConfigs
            services.AddMemoryCache(options =>
            {
                ArgumentNullException.ThrowIfNull(configuration);
                options.SizeLimit = 1024;
                options.ExpirationScanFrequency = TimeSpan.FromMinutes(2);
            });
            services.Configure<IpRateLimitOptions>(configuration.GetSection("IpRateLimiting"));
            services.Configure<IpRateLimitPolicies>(configuration.GetSection("IpRateLimitPolicies"));
            services.AddSingleton<IIpPolicyStore, MemoryCacheIpPolicyStore>();
            services.AddSingleton<IRateLimitCounterStore, MemoryCacheRateLimitCounterStore>();
            services.AddSingleton<IProcessingStrategy, AsyncKeyLockProcessingStrategy>();
            services.AddSingleton<IRateLimitConfiguration, RateLimitConfiguration>();
            #endregion RateLimitConfigs

            return services;
        }
    }
}



