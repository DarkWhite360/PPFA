using Microsoft.EntityFrameworkCore;
using Senac.ADS.PPFA.FinAntonio.Infrastructure.Configurations;
using Senac.ADS.PPFA.FinAntonio.Models;

namespace Senac.ADS.PPFA.FinAntonio.Infrastructure.Data
{
    public class FinAntonioDbContext : DbContext
    {
        public FinAntonioDbContext(DbContextOptions<FinAntonioDbContext> options)
            : base(options)
        {
        }

        public DbSet<Pessoa> Pessoas { get; set; }
        public DbSet<Conta> Contas { get; set; }
        public DbSet<FormaPagamento> FormasPagamento { get; set; }
        public DbSet<Movimentacao> Movimentacoes { get; set; }
        public DbSet<PagamentoMovimentacao> PagamentosMovimentacao { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfiguration(new PessoaConfiguration());
            modelBuilder.ApplyConfiguration(new ContaConfiguration());
            modelBuilder.ApplyConfiguration(new FormaPagamentoConfiguration());
            modelBuilder.ApplyConfiguration(new MovimentacaoConfiguration());
            modelBuilder.ApplyConfiguration(new PagamentoMovimentacaoConfiguration());
        }

    }
}