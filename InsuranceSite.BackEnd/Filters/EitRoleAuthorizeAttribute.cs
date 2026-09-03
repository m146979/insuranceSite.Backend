using InsuranceSite.BackEnd.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;



namespace InsuranceSite.BackEnd.Filters
{
    /// <summary>
    /// Requires the authenticated user to have at least one of the specified roles
    /// (matched case-insensitively, with EITSupport prefix tolerance).
    /// Must be used alongside [EitAuthorize] which validates the JWT cookie.
    /// </summary>
    [AttributeUsage(AttributeTargets.Method | AttributeTargets.Class)]
    internal sealed class EitRoleAuthorizeAttribute : Attribute, IAuthorizationFilter
    {
        private readonly string[] _roles;

        public EitRoleAuthorizeAttribute(params string[] roles)
        {
            _roles = roles;
        }

        public void OnAuthorization(AuthorizationFilterContext context)
        {
            ArgumentNullException.ThrowIfNull(context);
            if (context.ActionDescriptor.EndpointMetadata.OfType<IAllowAnonymous>().Any())
                return;

            if (context.HttpContext.ShouldSkipSecurityValidation())
                return;

            var user = context.HttpContext.User;
            if (user.Identity?.IsAuthenticated != true)
            {
                context.Result = new UnauthorizedObjectResult(new { message = "Unauthorized" });
                return;
            }

            var userRoles = user.FindAll("role").Select(r => r.Value).ToList();
            if (userRoles.Count == 0)
            {
                context.Result = new ObjectResult(new { message = "Forbidden: no roles assigned" })
                {
                    StatusCode = StatusCodes.Status403Forbidden
                };
                return;
            }

            var normalizedUserRoles = userRoles.Select(r => r.ToUpperInvariant()).ToHashSet();
            foreach (var requiredRole in _roles)
            {
                var target = requiredRole.ToUpperInvariant();
                // EITSupport prefix tolerance: "EITSupportUser" matches "eitsupport", "eitsupportuser".
                // Targets must be upper-cased because normalizedUserRoles is built with ToUpperInvariant.
                var targets = target.StartsWith("EITSUPPORT", StringComparison.Ordinal)
                    ? new[] { target, "EITSUPPORTUSER", "EITSUPPORT" }
                    : new[] { target };

                if (targets.Any(t => normalizedUserRoles.Contains(t)))
                    return;
            }

            context.Result = new ObjectResult(new { message = "Forbidden: insufficient role" })
            {
                StatusCode = StatusCodes.Status403Forbidden
            };
        }
    }

}
