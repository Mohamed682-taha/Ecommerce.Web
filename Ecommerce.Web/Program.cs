using DomainLayer.Models.IdentityModels;
using Ecommerce.Web.Extensions;
using Microsoft.AspNetCore.Identity;
using Persistence;
using Persistence.Data.DbContexts;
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
            builder.Services.AddIdentitySerives(builder.Configuration);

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

            app.UseAuthentication();
            app.UseAuthorization();
            app.MapControllers();
            app.Run();
        }
    }
}
