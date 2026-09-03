using InsuranceSite.BackEnd.Extensions;
using InsuranceSite.BackEnd.Services.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;


namespace InsuranceSite.BackEnd.Filters
{
    [AttributeUsage(AttributeTargets.Method | AttributeTargets.Class)]
    internal sealed class EitAuthorizeAttribute : Attribute, IAsyncAuthorizationFilter
    {
        public Task OnAuthorizationAsync(AuthorizationFilterContext context)
        {
            ArgumentNullException.ThrowIfNull(context);
            if (context.ActionDescriptor.EndpointMetadata.OfType<IAllowAnonymous>().Any())
                return Task.CompletedTask;
            if (context.HttpContext.ShouldSkipSecurityValidation())
                return Task.CompletedTask;

            return OnAuthorizationCoreAsync(context);
        }

        private static async Task OnAuthorizationCoreAsync(AuthorizationFilterContext context)
        {
            var httpContext = context.HttpContext;
            var jwtToken = context.HttpContext.Request.Cookies["__Host-JwtToken"]
                        ?? context.HttpContext.Request.Cookies["JwtToken"];
            if (string.IsNullOrEmpty(jwtToken))
            {
                context.Result = new UnauthorizedObjectResult(new { message = "Unauthorized: Missing JWT cookie" });
                return;
            }

            using var scope = httpContext.RequestServices.CreateScope();
            var tokenService = scope.ServiceProvider.GetRequiredService<ITokenService>();

            var (isValid, _) = await tokenService.ValidateTokenAsync(jwtToken).ConfigureAwait(false);
            if (!isValid)
            {
                context.Result = new UnauthorizedObjectResult(new { message = "Unauthorized: Invalid or expired token" });
            }
        }
    }

}

