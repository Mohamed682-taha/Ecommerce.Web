using DomainLayer.Models.IdentityModels;
using Microsoft.AspNetCore.Identity;
using Persistence.Data.DbContexts;

namespace Ecommerce.Web.Extensions
{
    public static class IdentityServiceRegistration
    {
        public static IServiceCollection AddIdentitySerives(this IServiceCollection services)
        {
            services.AddIdentity<AppUser,IdentityRole>()
                            .AddEntityFrameworkStores<StoreIdentityDbContext>();
            services.AddAuthentication();
            return services;
        }
    }
}
