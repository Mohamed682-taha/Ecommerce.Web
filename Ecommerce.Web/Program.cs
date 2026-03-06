using Ecommerce.Web.Extensions;
using Persistence;
using Service.ServicesRegistration;

namespace Ecommerce.Web
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            builder.Services.AddSwaggerServices();
            builder.Services.AddInfrastructureServices(builder.Configuration);
            builder.Services.AddApplicationServices();
            builder.Services.AddConfigureServices();

            var app = builder.Build();

            await app.MigrateDatabaseAndSeedAsync();

            // Configure the HTTP request pipeline.
            app.UseCustomExceptionHandler();
            if ( app.Environment.IsDevelopment() )
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }
            app.UseHttpsRedirection();
            app.UseStaticFiles();

            //app.UseAuthorization();
            app.MapControllers();
            app.Run();
        }
    }
}
