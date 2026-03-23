using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.DependencyInjection;
using ServiceAbstraction;
using System.Text;

namespace Presentation.Controllers.Helper
{
    public class CachedAttribute(int ExpireTimeInSeconds) : Attribute, IAsyncActionFilter
    {

        public async Task OnActionExecutionAsync(ActionExecutingContext context,ActionExecutionDelegate next)
        {
            // Before Executing Endpoint
            var Services = context.HttpContext.RequestServices;
            var CacheService = Services.GetRequiredService<ICacheService>();
            var CacheKey = GetCachedKey(context.HttpContext.Request);
            var CachedResponse = await CacheService.GetCachedDataAsync(CacheKey);
            if ( !string.IsNullOrEmpty(CachedResponse) )
            {
                context.Result = new ContentResult()
                {
                    Content = CachedResponse,
                    ContentType = "application/json",
                    StatusCode = StatusCodes.Status200OK
                };
                return;
            }

            var ExcutedActionContext = await next.Invoke();
            // After Executing Endpoint
            if ( ExcutedActionContext.Result is OkObjectResult result )
            {
                await CacheService.CacheDataAsync(CacheKey,result.Value,TimeSpan.FromSeconds(ExpireTimeInSeconds));
            }
        }

        private string GetCachedKey(HttpRequest request)
        {
            var KeyBuilder = new StringBuilder();
            KeyBuilder.Append(request.Path);// api/Products
            foreach ( var (key,value) in request.Query.OrderBy(x => x.Key) )
            {
                KeyBuilder.Append($"|{key}-{value}"); // api/Products|sort-name|pageIndex-1|pageSize-10
            }
            return KeyBuilder.ToString();
        }
    }
}
