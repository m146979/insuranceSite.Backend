using System.Globalization;
namespace InsuranceSite.BackEnd.Extensions
{
    internal static class HttpContextExtensions
    {
        public static bool IsSwaggerRequest(this HttpContext context)
        {
            ArgumentNullException.ThrowIfNull(context);
            // Path/referer are upper-cased, so the match literals must be upper-case too
            // (the original lower-case literals never matched — always returned false).
            var path = context.Request.Path.Value?.ToUpperInvariant() ?? string.Empty;
            var referer = context.Request.Headers.Referer.ToString().ToUpperInvariant();

            if (path.StartsWith("/SWAGGER", StringComparison.Ordinal) ||
                path.StartsWith("/API-DOCS", StringComparison.Ordinal) ||
                path.Contains("/SWAGGER.JSON", StringComparison.Ordinal))
            {
                return true;
            }

            if (!string.IsNullOrEmpty(referer) && referer.Contains("/SWAGGER", StringComparison.Ordinal))
            {
                return true;
            }

            return false;
        }

        public static bool ShouldSkipSecurityValidation(this HttpContext context)
        {
            ArgumentNullException.ThrowIfNull(context);
            var isDevelopment = context.RequestServices
                .GetRequiredService<IWebHostEnvironment>()
                .IsDevelopment();

            if (isDevelopment && context.IsSwaggerRequest())
                return true;

            var configuration = context.RequestServices.GetRequiredService<IConfiguration>();

            // MockMode disables authentication/CSRF/corpId validation. Program.cs refuses to
            // start with MockMode:Enabled=true outside Development, so only Development reaches here.
            return isDevelopment && configuration.GetValue<bool>("MockMode:Enabled");
        }
    }
}
