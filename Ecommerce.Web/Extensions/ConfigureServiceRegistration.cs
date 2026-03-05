using Ecommerce.Web.Factories;
using Microsoft.AspNetCore.Mvc;

namespace Ecommerce.Web.Extensions
{
    public static class ConfigureServiceRegistration
    {
        public static IServiceCollection AddConfigureServices(this IServiceCollection services)
        {
            services.Configure<ApiBehaviorOptions>((options) =>
            {
                options.InvalidModelStateResponseFactory = ApiValidationErrorBehaviour.ConfigureApiBehaviour;

            });
            return services;
        }
    }
}
