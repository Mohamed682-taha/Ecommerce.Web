
using DomainLayer.Interfaces;
using Ecommerce.Web.Extensions;
using Ecommerce.Web.Factories;
using Ecommerce.Web.Middlewares;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Persistence;
using Persistence.Data.DbContexts;
using Persistence.Repositories;
using Service;
using Service.MappingProfiles;
using Service.ServicesRegistration;
using ServiceAbstraction;
using Shared.ErrorModels;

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

            await app.SeedDatabaseAsync();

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
