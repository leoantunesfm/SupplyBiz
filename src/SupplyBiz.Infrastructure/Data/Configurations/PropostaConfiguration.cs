using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SupplyBiz.Domain.Entities;

namespace SupplyBiz.Infrastructure.Data.Configurations;

/// <summary>
/// Configuração de mapeamento EF para Proposta.
/// </summary>
public class PropostaConfiguration : IEntityTypeConfiguration<Proposta>
{
    public void Configure(EntityTypeBuilder<Proposta> builder)
    {
        builder.ToTable("Propostas");

        builder.HasKey(p => p.Id);

        builder.Property(p => p.Codigo)
            .IsRequired()
            .HasMaxLength(50);

        builder.HasIndex(p => p.Codigo).IsUnique();

        builder.Property(p => p.Status)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(20);

        builder.Property(p => p.DataEnvio);

        builder.Property(p => p.ValidadeDias)
            .IsRequired();

        builder.Property(p => p.CondicoesComerciais)
            .HasMaxLength(2000);

        builder.Property(p => p.Observacoes)
            .HasMaxLength(2000);

        builder.Property(p => p.DataCriacao)
            .IsRequired();

        builder.Property(p => p.DataAtualizacao);

        builder.HasOne(p => p.Cotacao)
            .WithMany()
            .HasForeignKey(p => p.CotacaoId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(p => p.EmpresaFornecedora)
            .WithMany()
            .HasForeignKey(p => p.EmpresaFornecedoraId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(p => p.Itens)
            .WithOne()
            .HasForeignKey(i => i.PropostaId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(p => p.CotacaoId);
        builder.HasIndex(p => p.EmpresaFornecedoraId);
        builder.HasIndex(p => p.Status);
    }
}
