using InsuranceSite.BackEnd.Application.Services.Authentication.Interfaces;
using InsuranceSite.BackEnd.Services.Authentication;

namespace Microsoft.Extensions.DependencyInjection
{
    internal static class AppTokenServiceRegistration
    {
        public static IServiceCollection AddAppTokenService(this IServiceCollection services)
        {
            services.AddSingleton<IServiceJobTokenProvider, ServiceJobTokenProvider>();
            services.AddSingleton<IAppTokenProvider, SharedAppTokenProvider>();
            services.AddHostedService<ServiceJobTokenService>();
            return services;
        }
    }
}
