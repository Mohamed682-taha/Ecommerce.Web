using DomainLayer.Interfaces;
using Ecommerce.Web.Middlewares;
using Microsoft.EntityFrameworkCore;
using Persistence.Data.DbContexts;

namespace Ecommerce.Web.Extensions
{
    public static class WebApplicationRegistration
    {
        public static async Task MigrateDatabaseAndSeedAsync(this WebApplication app)
        {
            using var Scope = app.Services.CreateScope();
            var services = Scope.ServiceProvider;
            var loggerFactory = services.GetRequiredService<ILoggerFactory>();
            var ServiceObject = services.GetRequiredService<IDataSeeding>();
            try
            {
                var dbContext = services.GetRequiredService<StoreDbContext>();
                var IdentityDbContext = services.GetRequiredService<StoreIdentityDbContext>();
                await dbContext.Database.MigrateAsync();
                await IdentityDbContext.Database.MigrateAsync();
                await ServiceObject.IdentityDataSeedAsync();
                await ServiceObject.DataSeedAsync();

            }
            catch ( Exception ex )
            {
                var logger = loggerFactory.CreateLogger<Program>();
                logger.LogError(ex,"An error occured while migrating database");
            }

        }

        public static IApplicationBuilder UseCustomExceptionHandler(this IApplicationBuilder app)
        {
            app.UseMiddleware<CustomExceptionMiddleware>();
            return app;
        }
    }
}
