using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Senac.ADS.PPFA.FinAntonio.Models;

namespace Senac.ADS.PPFA.FinAntonio.Infrastructure.Configurations
{
    public class PagamentoMovimentacaoConfiguration
        : IEntityTypeConfiguration<PagamentoMovimentacao>
    {
        public void Configure(EntityTypeBuilder<PagamentoMovimentacao> builder)
        {
            builder.ToTable("PagamentoMovimentacao");

            builder.HasKey(p => p.Codigo);

            builder.Property(p => p.Codigo)
                .ValueGeneratedOnAdd();

            builder.HasOne(p => p.Movimentacao)
                .WithMany(m => m.Pagamentos)
                .HasForeignKey(p => p.CodigoMovimentacao)
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(p => p.Conta)
                .WithMany()
                .HasForeignKey(p => p.CodigoConta)
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(p => p.FormaPagamento)
                .WithMany()
                .HasForeignKey(p => p.CodigoFormaPagamento)
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);

            var conversaoData = new ValueConverter<DateOnly, DateTime>(
                data => data.ToDateTime(TimeOnly.MinValue),
                data => DateOnly.FromDateTime(data)
            );

            builder.Property(p => p.DataPagamento)
                .HasConversion(conversaoData)
                .HasColumnType("date")
                .IsRequired();

            builder.Property(p => p.ValorPago)
                .HasPrecision(15, 2)
                .IsRequired();
        }
    }
}
