
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Senac.ADS.PPFA.FinAntonio.Models;

namespace Senac.ADS.PPFA.FinAntonio.Infrastructure.Configurations
{
    public class FormaPagamentoConfiguration : IEntityTypeConfiguration<FormaPagamento>
    {
        public void Configure(EntityTypeBuilder<FormaPagamento> builder)
        {
            builder.ToTable("FormaPagamento");

            builder.HasKey(f => f.Codigo);

            builder.Property(f => f.Codigo)
                .ValueGeneratedOnAdd();

            builder.Property(f => f.Descricao)
                .HasMaxLength(100)
                .IsRequired();

            builder.Property(f => f.BaixaSaldoConta)
                .IsRequired()
                .HasDefaultValue(false);

            builder.Property(f => f.Ativo)
                .HasDefaultValue(true);
        }
    }
}
