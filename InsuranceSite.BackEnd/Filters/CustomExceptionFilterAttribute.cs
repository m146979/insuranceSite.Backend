
using Microsoft.AspNetCore.Mvc.Filters;
using Serilog;

namespace InsuranceSite.BackEnd.Filters
{
    [AttributeUsage(AttributeTargets.Method | AttributeTargets.Class)]
    internal sealed class CustomExceptionAttribute : ExceptionFilterAttribute
    {
        public CustomExceptionAttribute()
        {

        }

        public override void OnException(ExceptionContext context)
        {
            ArgumentNullException.ThrowIfNull(context);
            Log.Error(context.Exception, context.Exception.Message);
            base.OnException(context);
        }
    }
}

