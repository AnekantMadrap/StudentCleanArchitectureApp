using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using StudentCleanArchApp.core.Interfaces;
using StudentCleanArchApp.infrastructure.Data;
using StudentCleanArchApp.infrastructure.Repository;

namespace StudentCleanArchApp.infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructureDI(this IServiceCollection services)
        {
            services.AddDbContext<AppDbContext>(option =>
            {
                option.UseSqlServer("Server=DESKTOP-P5ECM7U;Database=StudentDb;Trusted_Connection=True;TrustServerCertificate=True;");
            });

            services.AddScoped<IStudentRepository, StudentRepository>();
            return services;
        }

    }
}
