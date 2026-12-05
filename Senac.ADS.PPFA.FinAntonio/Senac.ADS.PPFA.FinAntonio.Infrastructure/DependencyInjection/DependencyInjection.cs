using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Senac.ADS.PPFA.FinAntonio.Infrastructure.Data;

namespace Senac.ADS.PPFA.FinAntonio.Infrastructure.DependencyInjection
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(
            this IServiceCollection services)
        {
            var connectionString = DatabaseConfiguration.GetConnectionString();

            services.AddDbContextFactory<FinAntonioDbContext>(options =>
            {
                options.UseMySQL(connectionString);
            });

            return services;
        }
    }
}