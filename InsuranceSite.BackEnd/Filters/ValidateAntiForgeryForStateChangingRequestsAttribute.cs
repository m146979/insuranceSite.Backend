using InsuranceSite.BackEnd.Extensions;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;


namespace InsuranceSite.BackEnd.Filters
{
    [AttributeUsage(AttributeTargets.Method | AttributeTargets.Class)]
    internal sealed class ValidateAntiForgeryForStateChangingRequestsAttribute : Attribute, IAsyncAuthorizationFilter
    {
        public Task OnAuthorizationAsync(AuthorizationFilterContext context)
        {
            ArgumentNullException.ThrowIfNull(context);

            var httpContext = context.HttpContext;
            var httpMethod = httpContext.Request.Method;
            if (httpContext.ShouldSkipSecurityValidation())
            {
                return Task.CompletedTask;
            }

            return OnAuthorizationCoreAsync(context, httpContext, httpMethod);
        }

        private static async Task OnAuthorizationCoreAsync(AuthorizationFilterContext context, HttpContext httpContext, string httpMethod)
        {
            if (httpMethod == "POST" || httpMethod == "PUT" || httpMethod == "DELETE" || httpMethod == "PATCH")
            {
                var endpoint = httpContext.GetEndpoint();
                if (endpoint != null)
                {
                    var ignoreAntiforgeryMetadata = endpoint.Metadata
                        .GetMetadata<Microsoft.AspNetCore.Mvc.IgnoreAntiforgeryTokenAttribute>();

                    if (ignoreAntiforgeryMetadata != null)
                    {
                        return;
                    }
                }

                var antiforgery = httpContext.RequestServices.GetRequiredService<IAntiforgery>();

                try
                {
                    await antiforgery.ValidateRequestAsync(httpContext).ConfigureAwait(false);
                }
                catch (AntiforgeryValidationException)
                {
                    context.Result = new BadRequestObjectResult(new
                    {
                        title = "خطای اعتبارسنجی امنیتی",
                        status = StatusCodes.Status400BadRequest,
                        error = "توکن امنیتی (XSRF) نامعتبر یا منقضی شده است",
                        correlationId = httpContext.TraceIdentifier
                    });
                }
            }
        }
    }

}
