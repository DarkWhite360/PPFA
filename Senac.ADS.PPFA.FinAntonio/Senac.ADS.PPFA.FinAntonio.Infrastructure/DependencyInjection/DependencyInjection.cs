using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Senac.ADS.PPFA.FinAntonio.Infrastructure.Data;
using Senac.ADS.PPFA.FinAntonio.Infrastructure.Repositories;
using Senac.ADS.PPFA.FinAntonio.Infrastructure.Repositories.Interfaces;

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

            services.AddScoped<IPessoaRepository, PessoaRepository>();
            services.AddScoped<IContaRepository, ContaRepository>();
            services.AddScoped<IFormaPagamentoRepository, FormaPagamentoRepository>();
            services.AddScoped<IMovimentacaoRepository, MovimentacaoRepository>();
            services.AddScoped<IPagamentoMovimentacaoRepository, PagamentoMovimentacaoRepository>();


            return services;
        }
    }
}