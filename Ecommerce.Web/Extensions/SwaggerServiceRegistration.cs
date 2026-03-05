namespace Ecommerce.Web.Extensions
{
    public static class SwaggerServiceRegistration
    {
        public static void AddSwaggerServices(this IServiceCollection services)
        {
            services.AddEndpointsApiExplorer();
            services.AddSwaggerGen();
        }
    }
}
