using Microsoft.Extensions.DependencyInjection;
using Service.MappingProfiles;
using ServiceAbstraction;

namespace Service.ServicesRegistration
{
    public static class ApplicationServiceRegistration
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            services.AddAutoMapper(p => p.AddProfile(new ProductProfile()));
            services.AddScoped<IServiceManager,ServiceManager>();
            services.AddSingleton<PictureResolver>();
            return services;
        }
    }
}
