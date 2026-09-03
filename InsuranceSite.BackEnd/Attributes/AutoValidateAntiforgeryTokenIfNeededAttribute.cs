using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;


namespace InsuranceSite.BackEnd.Attributes
{
    [AttributeUsage(AttributeTargets.Method | AttributeTargets.Class)]
    internal sealed class AutoValidateAntiforgeryTokenIfNeededAttribute : Attribute, IAuthorizationFilter
    {
        private readonly IAntiforgery _antiforgery;

        public AutoValidateAntiforgeryTokenIfNeededAttribute(IAntiforgery antiforgery)
        {
            _antiforgery = antiforgery;
        }

        public void OnAuthorization(AuthorizationFilterContext context)
        {
            ArgumentNullException.ThrowIfNull(context);
            var method = context.HttpContext.Request.Method;

            if (HttpMethods.IsPost(method) ||
                HttpMethods.IsPut(method) ||
                HttpMethods.IsDelete(method) ||
                HttpMethods.IsPatch(method))
            {
                try
                {
                    _antiforgery.ValidateRequestAsync(context.HttpContext).GetAwaiter().GetResult();
                }
                catch (AntiforgeryValidationException)
                {
                    context.Result = new UnauthorizedResult();
                }
            }
        }
    }

}

