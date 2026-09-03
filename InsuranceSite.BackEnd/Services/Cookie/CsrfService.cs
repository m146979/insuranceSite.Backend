using Microsoft.AspNetCore.Antiforgery;
using InsuranceSite.BackEnd.Common.Extensions;

namespace InsuranceSite.BackEnd.Application.Services
{
    internal interface ICsrfService
    {
        void SetCsrfCookie(HttpContext context);
        Task<bool> ValidateCsrfTokenAsync(HttpContext context);
    }

    internal sealed class CsrfService : ICsrfService
    {
        private readonly IAntiforgery _antiforgery;
        private readonly IWebHostEnvironment _environment;
        private readonly IConfiguration _configuration;

        public CsrfService(
            IAntiforgery antiforgery,
            IWebHostEnvironment environment,
            IConfiguration configuration)
        {
            _antiforgery = antiforgery;
            _environment = environment;
            _configuration = configuration;
        }

        public void SetCsrfCookie(HttpContext context)
        {
            ArgumentNullException.ThrowIfNull(context);
            var tokens = _antiforgery.GetAndStoreTokens(context);
            var cookieDomain = _configuration["Authentication:CookieDomain"].EmptyToNull();
            var sessionLifetime = _configuration.GetValue<int>("Authentication:SessionLifetimeMinutes", 60);

            // SECURITY: XSRF-TOKEN is HttpOnly=false by design (the SPA reads it for the double-submit
            // anti-CSRF pattern). It does NOT carry the auth JWT. Secure is set in non-Development. The
            // auth JWT cookie (HttpOnly) is the protected one and is never readable by script.
            context.Response.Cookies.Append(
                "XSRF-TOKEN",
                tokens.RequestToken!,
                new CookieOptions
                {
                    HttpOnly = false,
                    Secure = !_environment.IsDevelopment(),
                    SameSite = _environment.IsDevelopment() ? SameSiteMode.Lax : SameSiteMode.None,
                    Path = "/",
                    IsEssential = true,
                    MaxAge = TimeSpan.FromMinutes(sessionLifetime),
                    Domain = cookieDomain
                }
            );
        }

        public async Task<bool> ValidateCsrfTokenAsync(HttpContext context)
        {
            try
            {
                await _antiforgery.ValidateRequestAsync(context).ConfigureAwait(false);
                return true;
            }
            catch (AntiforgeryValidationException)
            {
                return false;
            }
        }
    }
}

