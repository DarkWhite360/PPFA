using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using MySql.EntityFrameworkCore.Extensions;

namespace Senac.ADS.PPFA.FinAntonio.Infrastructure.Data
{
    public class FinAntonioDbContextFactory : IDesignTimeDbContextFactory<FinAntonioDbContext>
    {
        public FinAntonioDbContext CreateDbContext(string[] args)
        {
            var connectionString = DatabaseConfiguration.GetConnectionString();

            var optionsBuilder = new DbContextOptionsBuilder<FinAntonioDbContext>();

            optionsBuilder.UseMySQL(connectionString);

            return new FinAntonioDbContext(optionsBuilder.Options);
        }
    }
}
