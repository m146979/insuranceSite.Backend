using InsuranceSite.BackEnd.Extensions;
using InsuranceSite.BackEnd.Common.Extensions;
using Microsoft.AspNetCore.Antiforgery;

namespace InsuranceSite.BackEnd.WebAPI.Middlewares
{
    internal sealed class CsrfTokenMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly IAntiforgery _antiforgery;
        private readonly IWebHostEnvironment _environment;
        private readonly IConfiguration _configuration;
        private readonly ILogger<CsrfTokenMiddleware> _logger;

        public CsrfTokenMiddleware(
            RequestDelegate next,
            IAntiforgery antiforgery,
            IWebHostEnvironment environment,
            IConfiguration configuration,
            ILogger<CsrfTokenMiddleware> logger)
        {
            _next = next;
            _antiforgery = antiforgery;
            _environment = environment;
            _configuration = configuration;
            _logger = logger;
        }

        public Task InvokeAsync(HttpContext context)
        {
            ArgumentNullException.ThrowIfNull(context);
            return InvokeCoreAsync(context);
        }

        private async Task InvokeCoreAsync(HttpContext context)
        {
            if (context.ShouldSkipSecurityValidation())
            {
                await _next(context).ConfigureAwait(false);
                return;
            }

            var path = context.Request.Path.Value?.ToUpperInvariant() ?? string.Empty;
            var isLogoutEndpoint = path.EndsWith("/logout", StringComparison.Ordinal);

            if (isLogoutEndpoint)
            {
                _logger.LogInformation("Logout endpoint detected, cookies will be cleared by controller");
            }

            if (HttpMethods.IsGet(context.Request.Method) &&
                !context.Request.Path.StartsWithSegments("/api", StringComparison.Ordinal))
            {
                var tokens = _antiforgery.GetAndStoreTokens(context);
                SetCsrfCookie(context, tokens.RequestToken!);
            }

            await _next(context).ConfigureAwait(false);
        }

        private void SetCsrfCookie(HttpContext context, string token)
        {
            var cookieDomain = _configuration["Authentication:CookieDomain"].EmptyToNull();
            var sessionLifetime = _configuration.GetValue<int>("Authentication:SessionLifetimeMinutes", 60);

            // SECURITY: XSRF-TOKEN is HttpOnly=false by design (the SPA reads it for the double-submit
            // anti-CSRF pattern); it does not carry the auth JWT. Secure is set in non-Development.
            context.Response.Cookies.Append(
                "XSRF-TOKEN",
                token,
                new CookieOptions
                {
                    HttpOnly = false,
                    Secure = !_environment.IsDevelopment(),
                    SameSite = SameSiteMode.None,
                    Path = "/",
                    IsEssential = true,
                    MaxAge = TimeSpan.FromMinutes(sessionLifetime),
                    Domain = cookieDomain
                }
            );

            _logger.LogDebug("CSRF cookie set with token: {TokenPrefix}...", token.Substring(0, Math.Min(10, token.Length)));
        }
    }
}

