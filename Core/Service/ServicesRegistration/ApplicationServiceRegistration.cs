using AutoMapper;
using DomainLayer.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using Service.MappingProfiles;
using ServiceAbstraction;

namespace Service.ServicesRegistration
{
    public static class ApplicationServiceRegistration
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            services.AddAutoMapper(p => p.AddProfiles(new List<Profile> { new ProductProfile(),new BasketProfile(),new OrderProfile() }));
            services.AddScoped<IServiceManager,ServiceManager>();
            services.AddSingleton<PictureResolver>();
            services.AddSingleton<OrderPictureResolver>();
            services.AddSingleton<ICacheService,CacheService>();
            services.AddScoped<IPaymentService,PaymentService>();
            return services;
        }
    }
}
