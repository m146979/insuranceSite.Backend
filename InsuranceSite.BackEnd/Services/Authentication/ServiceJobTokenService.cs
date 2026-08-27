using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Login;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.Login;
using InsuranceSite.BackEnd.Application.Services.Authentication.Interfaces;
using MediatR;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace InsuranceSite.BackEnd.Services.Authentication
{
    internal class ServiceJobTokenService : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<ServiceJobTokenService> _logger;
        private readonly TimeSpan _refreshInterval;

        private static string? _currentAuthenticationToken;
        private static string? _currentAppToken;

        private static void SetTokens(string? authToken, string? appToken)
        {
            if (authToken is not null) Volatile.Write(ref _currentAuthenticationToken, authToken);
            if (appToken is not null) Volatile.Write(ref _currentAppToken, appToken);
        }

        public ServiceJobTokenService(
            IServiceScopeFactory scopeFactory,
            IConfiguration configuration,
            ILogger<ServiceJobTokenService> logger)
        {
            _scopeFactory = scopeFactory;
            _logger = logger;

            var minutes = configuration.GetValue<int?>("Authentication:ServiceJobRefreshMinutes") ?? 50;
            _refreshInterval = TimeSpan.FromMinutes(Math.Max(1, minutes));
        }

        public static string? CurrentAuthenticationToken => _currentAuthenticationToken;

        public static string? CurrentAppToken => _currentAppToken;

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _ = RefreshAsync(stoppingToken);

            using var timer = new PeriodicTimer(_refreshInterval);
            try
            {
                while (await timer.WaitForNextTickAsync(stoppingToken).ConfigureAwait(false))
                {
                    await RefreshAsync(stoppingToken).ConfigureAwait(false);
                }
            }
            catch (OperationCanceledException)
            {
                // Expected during graceful shutdown; nothing to do.
            }
        }

        private async Task RefreshAsync(CancellationToken cancellationToken)
        {
            try
            {
                using var scope = _scopeFactory.CreateScope();
                var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();

                try
                {
                    var appLogin = await mediator.Send<AppLoginResponse>(new AppLoginRequest(), cancellationToken).ConfigureAwait(false);
                    if (!string.IsNullOrWhiteSpace(appLogin?.AppToken))
                    {
                        SetTokens(null, appLogin.AppToken);                        SetTokens(null, appLogin.AppToken);
                        _logger.LogInformation("appToken refreshed successfully.");
                    }
                    else
                    {
                        _logger.LogWarning("AppLogin returned no appToken; keeping previous value.");
                    }
                }
                catch (OperationCanceledException) { throw; }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "appToken refresh failed; will retry on next tick.");
                }

                try
                {
                    var response = await mediator.Send<ServiceJobLoginResponse>(new ServiceJobLoginRequest(), cancellationToken).ConfigureAwait(false);
                    if (!string.IsNullOrWhiteSpace(response?.AuthenticationToken))
                    {
                        SetTokens(response.AuthenticationToken, null);
                        _logger.LogInformation("ServiceJob authenticationToken refreshed successfully.");
                    }
                    else
                    {
                        _logger.LogWarning("ServiceJob login returned no authenticationToken; keeping previous token.");
                    }
                }
                catch (OperationCanceledException) { throw; }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "ServiceJob authenticationToken refresh failed; will retry on next tick.");
                }
            }
            catch (OperationCanceledException)
            {
                // Expected during graceful shutdown; nothing to do.
            }
        }
    }

    internal class ServiceJobTokenProvider : IServiceJobTokenProvider
    {
        public string? GetToken() => ServiceJobTokenService.CurrentAuthenticationToken;
    }

    internal class SharedAppTokenProvider : IAppTokenProvider
    {
        public string? GetToken() => ServiceJobTokenService.CurrentAppToken;
    }
}
