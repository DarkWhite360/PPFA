using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Senac.ADS.PPFA.FinAntonio.Models;

namespace Senac.ADS.PPFA.FinAntonio.Infrastructure.Configurations
{
    public class MovimentacaoConfiguration : IEntityTypeConfiguration<Movimentacao>
    {
        public void Configure(EntityTypeBuilder<Movimentacao> builder)
        {
            builder.ToTable("Movimentacao");

            builder.HasKey(m => m.Codigo);

            builder.Property(m => m.Codigo)
                .ValueGeneratedOnAdd();

            builder.HasOne(m => m.Pessoa)
                .WithMany(p => p.Movimentacoes)
                .HasForeignKey(m => m.CodigoPessoa)
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);

            builder.Property(m => m.Descricao)
                .HasMaxLength(200)
                .IsRequired();

            var conversaoData = new ValueConverter<DateOnly, DateTime>(
                data => data.ToDateTime(TimeOnly.MinValue),
                data => DateOnly.FromDateTime(data)
            );

            builder.Property(m => m.DataMovimentacao)
                .HasConversion(conversaoData)
                .HasColumnType("date")
                .IsRequired();

            builder.Property(m => m.DataVencimento)
                .HasConversion(conversaoData)
                .HasColumnType("date")
                .IsRequired();

            builder.Property(m => m.ValorTotal)
                .HasPrecision(15, 2)
                .IsRequired();

            builder.HasMany(m => m.Pagamentos)
                .WithOne(p => p.Movimentacao)
                .HasForeignKey(p => p.CodigoMovimentacao)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
