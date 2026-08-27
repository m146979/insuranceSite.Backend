using InsuranceSite.BackEnd.Common.Constants;
using InsuranceSite.BackEnd.Infrastructure.DelegatingHandlers.HttpClient;
using InsuranceSite.BackEnd.Infrastructure.Logging;
using InsuranceSite.BackEnd.Infrastructure.Mock;
using InsuranceSite.BackEnd.Application.Mock;
using InsuranceSite.BackEnd.Infrastructure.Services;
using InsuranceSite.BackEnd.Infrastructure.Services.Caching;
using InsuranceSite.BackEnd.Common.Messages;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Serilog;
using Polly;
using Polly.Extensions.Http;
using Polly.Timeout;

namespace Microsoft.Extensions.DependencyInjection
{
    public static partial class DependencyInjection
    {
        public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
        {
            var retryPolicy = HttpPolicyExtensions
                .HandleTransientHttpError()
                .Or<TimeoutRejectedException>()
                .WaitAndRetryAsync(3, retryAttempt => TimeSpan.FromSeconds(Math.Pow(2, retryAttempt)),
                    onRetry: (outcome, timespan, retryAttempt, context) =>
                    {
                        Log.Information("Retrying HTTP request. Attempt {RetryAttempt} after {TimeSpan} due to {Outcome}",
                            retryAttempt, timespan, outcome.Exception?.Message ?? outcome.Result?.StatusCode.ToString());
                    });

            var timeoutPolicy = Policy
                .TimeoutAsync<HttpResponseMessage>(TimeSpan.FromMinutes(15), TimeoutStrategy.Optimistic,
                    onTimeoutAsync: (context, timespan, task) =>
                    {
                        ArgumentNullException.ThrowIfNull(configuration);
                        Log.Warning("HTTP request timed out after {TimeSpan}", timespan);
                        return Task.CompletedTask;
                    });

            var policyWrap = Policy.WrapAsync(retryPolicy, timeoutPolicy);

            services.AddTransient<LoggingHttpMessageHandler>();
            services.AddTransient<EitHttpClientHeaderHandler>();

            services.AddHttpClient(AppConstants.EitHttpClient)
                .ConfigureHttpClient(c => c.Timeout = System.Threading.Timeout.InfiniteTimeSpan)
                .AddHttpMessageHandler<EitHttpClientHeaderHandler>()
                .AddHttpMessageHandler<LoggingHttpMessageHandler>()
                .AddPolicyHandler(policyWrap)
                .SetHandlerLifetime(TimeSpan.FromMinutes(5));

            services.AddScoped<IEitHttpClientFactory, EitHttpClientFactory>();
            services.AddSingleton<ICacheService, MemoryCacheService>();

            services.Configure<MockModeOptions>(configuration.GetSection(MockModeOptions.SectionName));
            services.AddSingleton<ILoginFlowMockService, LoginFlowMockService>();
            services.AddSingleton<IMockResponseProvider, MockResponseProvider>();
            services.AddTransient(typeof(MediatR.IPipelineBehavior<,>), typeof(MockModePipelineBehavior<,>));

            return services;
        }
    }

}


