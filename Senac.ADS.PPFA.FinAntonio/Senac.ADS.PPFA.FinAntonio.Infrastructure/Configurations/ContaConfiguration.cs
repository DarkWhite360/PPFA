
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Senac.ADS.PPFA.FinAntonio.Models;

namespace Senac.ADS.PPFA.FinAntonio.Infrastructure.Configurations
{
    public class ContaConfiguration : IEntityTypeConfiguration<Conta>
    {
        public void Configure(EntityTypeBuilder<Conta> builder)
        {

            builder.ToTable("Conta");

            builder.HasKey(c => c.Codigo);

            builder.Property(c => c.Codigo)
                .ValueGeneratedOnAdd();

            builder.HasOne(c => c.Pessoa)
                .WithMany(p => p.Contas)
                .HasForeignKey(c => c.CodigoPessoa)
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);

            builder.Property(c => c.Descricao)
                .HasMaxLength(100)
                .IsRequired();

            builder.Property(c => c.Agencia)
                .HasMaxLength(10)
                .IsRequired();

            builder.Property(c => c.ContaNumero)
                .HasMaxLength(20)
                .IsRequired();

            builder.Property(c => c.DigitoVerificador)
                .HasMaxLength(2)
                .IsRequired();

            builder.Property(c => c.InstituicaoFinanceira)
                .HasMaxLength(100)
                .IsRequired();

            builder.Property(c => c.SaldoInicial)
                .HasPrecision(15, 2)
                .HasDefaultValue(0m);

            builder.Property(c => c.GerenteConta)
                .HasMaxLength(150)
                .IsRequired(false);

            builder.Property(c => c.Ativo)
                .HasDefaultValue(true);
        }
    }
}
