
using System.Collections.Generic;

using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using System.Linq;

namespace InsuranceSite.BackEnd.Middlewares
{
    internal sealed class SecurityHeadersSanitizerMiddleware
    {
        private readonly RequestDelegate _next;

        private static readonly HashSet<string> SensitiveHeaders =
            new HashSet<string>(
                new[]
                {
                    "Server",
                    "X-Powered-By",
                    "X-AspNet-Version",
                    "X-AspNetMvc-Version",
                    "X-AspNetCore-Version",
                    "X-SourceFiles",
                    "X-Debug",
                    "X-Debug-Token",
                    "X-Debug-Token-Link",
                    "X-StackTrace",
                    "X-Application-Context",
                    "X-B3-TraceId",
                    "X-B3-SpanId",
                    "X-Original-URL",
                    "X-Rewrite-URL",
                    "X-Runtime",
                    "X-Version",
                    "X-Backend-Server",
                    "X-Served-By",
                    "Via",
                    "X-Cache",
                    "X-Cache-Status",
                    "X-Varnish",
                    "X-Generator",
                    "X-Drupal-Cache",
                    "X-Drupal-Dynamic-Cache",
                    "X-Drupal-Cache-Tags",
                    "X-Drupal-Cache-Contexts"
                },
                System.StringComparer.OrdinalIgnoreCase);

        public SecurityHeadersSanitizerMiddleware(RequestDelegate next)
        {
            ArgumentNullException.ThrowIfNull(next);
            _next = next;
        }

        public Task InvokeAsync(HttpContext context)
        {
            ArgumentNullException.ThrowIfNull(context);

            return InvokeCoreAsync(context);
        }

        private async Task InvokeCoreAsync(HttpContext context)
        {
            context.Response.OnStarting(OnResponseStarting, context.Response);

            await _next(context).ConfigureAwait(false);
        }

        private static Task OnResponseStarting(object state)
        {
            if (state is HttpResponse response)
            {
                SanitizeHeaders(response.Headers);
            }
            return Task.CompletedTask;
        }

        private static void SanitizeHeaders(IHeaderDictionary headers)
        {
            if (headers is null || headers.Count == 0)
                return;

            foreach (var headerName in SensitiveHeaders.Where(headers.ContainsKey))
            {
                headers.Remove(headerName);
            }
        }
    }

    internal static class SecurityHeadersSanitizerMiddlewareExtensions
    {
        public static IApplicationBuilder UseSecurityHeadersSanitizer(this IApplicationBuilder app)
        {
            return app.UseMiddleware<SecurityHeadersSanitizerMiddleware>();
        }
    }
}
