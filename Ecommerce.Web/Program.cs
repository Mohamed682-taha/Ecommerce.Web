
using DomainLayer.Interfaces;
using Ecommerce.Web.Factories;
using Ecommerce.Web.Middlewares;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Persistence;
using Persistence.Data.DbContexts;
using Persistence.Repositories;
using Service;
using Service.MappingProfiles;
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
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();
            builder.Services.AddDbContext<StoreDbContext>(options =>
            {
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefautConnection"));
            });
            builder.Services.AddScoped<IDataSeeding,DataSeeding>();
            builder.Services.AddScoped<IUnitOfWork,UnitOfWork>();
            builder.Services.AddAutoMapper(p => p.AddProfile(new ProductProfile()));
            builder.Services.AddScoped<IServiceManager,ServiceManager>();
            builder.Services.AddSingleton<PictureResolver>();
            builder.Services.Configure<ApiBehaviorOptions>((options) =>
            {
                options.InvalidModelStateResponseFactory = ApiValidationErrorBehaviour.ConfigureApiBehaviour;

            });

            var app = builder.Build();

            var Scope = app.Services.CreateScope();
            var ServiceObject = Scope.ServiceProvider.GetRequiredService<IDataSeeding>();
            await ServiceObject.DataSeedAsync();

            // Configure the HTTP request pipeline.

            app.UseMiddleware<CustomExceptionMiddleware>();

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
