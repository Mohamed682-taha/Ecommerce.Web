using Microsoft.AspNetCore.Mvc;
using Shared.ErrorModels;

namespace Ecommerce.Web.Factories
{
    static class ApiValidationErrorBehaviour
    {
        public static IActionResult ConfigureApiBehaviour(ActionContext context)
        {
            var errors = context.ModelState.Where(M => M.Value!.Errors.Any()).Select(M => new ValidationError()
            {
                Field = M.Key,
                Errors = M.Value!.Errors.Select(M => M.ErrorMessage)
            });

            var response = new ValidationErrorToReturn()
            {
                ValidationErrors = errors
            };
            return new BadRequestObjectResult(response);
        }
    }
}
