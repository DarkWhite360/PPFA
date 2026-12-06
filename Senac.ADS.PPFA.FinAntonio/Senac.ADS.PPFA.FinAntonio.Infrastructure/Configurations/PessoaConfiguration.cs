using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Senac.ADS.PPFA.FinAntonio.Models;

namespace Senac.ADS.PPFA.FinAntonio.Infrastructure.Configurations
{
    public class PessoaConfiguration : IEntityTypeConfiguration<Pessoa>
    {
        public void Configure(EntityTypeBuilder<Pessoa> builder)
        {

            builder.ToTable("Pessoa");

            builder.HasKey(p => p.Codigo);

            builder.Property(p => p.Codigo)
                .ValueGeneratedOnAdd();

            builder.Property(p => p.Nome)
                .HasMaxLength(150)
                .IsRequired();

            builder.Property(p => p.Cpf)
                .HasMaxLength(11)
                .IsRequired();

            builder.HasIndex(p => p.Cpf)
                .IsUnique();

            builder.Property(p => p.Rg)
                .HasMaxLength(20)
                .IsRequired(false);

            builder.Property(p => p.DataNascimento)
                .HasConversion(
                    v => v.ToDateTime(TimeOnly.MinValue),
                     v => DateOnly.FromDateTime(v)
                )
                .HasColumnType("date")
                .IsRequired();

            builder.Property(p => p.Uf)
                .HasMaxLength(2)
                .IsRequired();

            builder.Property(p => p.Cidade)
                .HasMaxLength(100)
                .IsRequired();

            builder.Property(p => p.EnderecoRua)
                .HasMaxLength(150)
                .IsRequired();

            builder.Property(p => p.EnderecoNumero)
                .IsRequired(false);

            builder.Property(p => p.EnderecoComplemento)
                .HasMaxLength(100)
                .IsRequired(false);

            builder.Property(p => p.Cep)
                .HasMaxLength(8)
                .IsRequired();

            builder.Property(p => p.Ativo)
                .HasDefaultValue(true);

            builder.HasMany(p => p.Contas)
                .WithOne(c => c.Pessoa)
                .HasForeignKey(c => c.CodigoPessoa)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(p => p.Movimentacoes)
                .WithOne(m => m.Pessoa)
                .HasForeignKey(m => m.CodigoPessoa)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
