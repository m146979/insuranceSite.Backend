using Microsoft.AspNetCore.Mvc.Filters;
using System.Linq;
using FluentValidation;


namespace InsuranceSite.BackEnd.Filters
{
    [AttributeUsage(AttributeTargets.Method | AttributeTargets.Class)]
    internal sealed class ModelStateValidationAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            ArgumentNullException.ThrowIfNull(context);
            if (context.ModelState.IsValid)
                return;

            var errors = context.ModelState
                .Where(kvp => kvp.Value?.Errors?.Count > 0)
                .SelectMany(kvp => kvp.Value!.Errors.Select(e => e.ErrorMessage))
                .Where(msg => !string.IsNullOrWhiteSpace(msg))
                .ToList();

            var combinedMessage = string.Join(" | ", errors);

            throw new ValidationException(combinedMessage);
        }
    }

}
