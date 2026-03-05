using DomainLayer.Interfaces;
using Ecommerce.Web.Middlewares;

namespace Ecommerce.Web.Extensions
{
    public static class WebApplicationRegistration
    {
        public static async Task SeedDatabaseAsync(this WebApplication app)
        {
            var Scope = app.Services.CreateScope();
            var ServiceObject = Scope.ServiceProvider.GetRequiredService<IDataSeeding>();
            await ServiceObject.DataSeedAsync();
        }

        public static IApplicationBuilder UseCustomExceptionHandler(this IApplicationBuilder app)
        {
            app.UseMiddleware<CustomExceptionMiddleware>();
            return app;
        }
    }
}
