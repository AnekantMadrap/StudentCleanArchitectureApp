using StudentCleanArchApp.Application;
using StudentCleanArchApp.infrastructure;

namespace StudentCleanArchApp
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddAppDI(this IServiceCollection services)
        {
            services.AddAppApplicationDI()
                .AddInfrastructureDI();
            return services;
        }

    }
}
