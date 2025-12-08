using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SupplyBiz.Domain.Entities;

namespace SupplyBiz.Infrastructure.Data.Configurations;

/// <summary>
/// Configuração de mapeamento EF para Empresa.
/// </summary>
public class EmpresaConfiguration : IEntityTypeConfiguration<Empresa>
{
    public void Configure(EntityTypeBuilder<Empresa> builder)
    {
        builder.ToTable("Empresas");

        builder.HasKey(e => e.Id);

        builder.Property(e => e.RazaoSocial)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(e => e.NomeFantasia)
            .IsRequired()
            .HasMaxLength(200);

        builder.OwnsOne(e => e.Cnpj, cnpj =>
        {
            cnpj.Property(c => c.Numero)
                .HasColumnName("Cnpj")
                .IsRequired()
                .HasMaxLength(14);

            cnpj.HasIndex(c => c.Numero).IsUnique();
        });

        builder.OwnsOne(e => e.Endereco, endereco =>
        {
            endereco.Property(en => en.Logradouro).HasColumnName("EnderecoLogradouro").HasMaxLength(200);
            endereco.Property(en => en.Numero).HasColumnName("EnderecoNumero").HasMaxLength(20);
            endereco.Property(en => en.Complemento).HasColumnName("EnderecoComplemento").HasMaxLength(100);
            endereco.Property(en => en.Bairro).HasColumnName("EnderecoBairro").HasMaxLength(100);
            endereco.Property(en => en.Cidade).HasColumnName("EnderecoCidade").HasMaxLength(100);
            endereco.Property(en => en.Estado).HasColumnName("EnderecoEstado").HasMaxLength(2);
            endereco.Property(en => en.Cep).HasColumnName("EnderecoCep").HasMaxLength(8);
        });

        builder.Property(e => e.Telefone)
            .HasMaxLength(20);

        builder.Property(e => e.Email)
            .HasMaxLength(200);

        builder.Property(e => e.Ativa)
            .IsRequired();

        builder.Property(e => e.DataCriacao)
            .IsRequired();

        builder.Property(e => e.DataAtualizacao);

        builder.Property<string>("_papeis")
            .HasColumnName("Papeis")
            .HasMaxLength(100);

        builder.HasMany(e => e.FornecedoresHomologados)
            .WithMany()
            .UsingEntity<Dictionary<string, object>>(
                "EmpresaFornecedorHomologado",
                j => j.HasOne<Empresa>().WithMany().HasForeignKey("FornecedorId"),
                j => j.HasOne<Empresa>().WithMany().HasForeignKey("CompradoraId"));
    }
}
