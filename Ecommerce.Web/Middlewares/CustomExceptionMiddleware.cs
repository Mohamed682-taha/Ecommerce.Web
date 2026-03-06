using DomainLayer.Exceptions;
using Shared.ErrorModels;

namespace Ecommerce.Web.Middlewares
{
    public class CustomExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<CustomExceptionMiddleware> _logger;

        public CustomExceptionMiddleware(RequestDelegate Next,ILogger<CustomExceptionMiddleware> Logger)
        {
            _next = Next;
            _logger = Logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next.Invoke(context);
                await NotFoundEndpointHandler(context);
            }
            catch ( Exception ex )
            {
                //log error in console
                _logger.LogError(ex,"Something Went Wrong");
                await ExceptionHandler(context,ex);

            }
        }

        private static async Task ExceptionHandler(HttpContext context,Exception ex)
        {
            //set status code to 500
            context.Response.StatusCode = ex switch
            {
                NotFoundException => StatusCodes.Status404NotFound,
                BadRequestException => StatusCodes.Status400BadRequest,
                UnAuthorizedException => StatusCodes.Status401Unauthorized,
                _ => StatusCodes.Status500InternalServerError
            };

            //set response object
            var response = new ErrorToReturn()
            {
                StatusCode = context.Response.StatusCode,
                ErrorMessage = ex.Message
            };
            //change response object to json and change content-type to application/json
            await context.Response.WriteAsJsonAsync(response);
        }

        private static async Task NotFoundEndpointHandler(HttpContext context)
        {
            if ( context.Response.StatusCode == StatusCodes.Status404NotFound )
            {
                var response = new ErrorToReturn()
                {
                    StatusCode = StatusCodes.Status404NotFound,
                    ErrorMessage = $"Endpoint: {context.Request.Path} was not found"
                };
                await context.Response.WriteAsJsonAsync(response);
            }
        }
    }
}
