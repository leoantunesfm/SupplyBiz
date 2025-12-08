using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SupplyBiz.Domain.Entities;

namespace SupplyBiz.Infrastructure.Data.Configurations;

/// <summary>
/// Configuração de mapeamento EF para Cotação.
/// </summary>
public class CotacaoConfiguration : IEntityTypeConfiguration<Cotacao>
{
    public void Configure(EntityTypeBuilder<Cotacao> builder)
    {
        builder.ToTable("Cotacoes");

        builder.HasKey(c => c.Id);

        builder.Property(c => c.Codigo)
            .IsRequired()
            .HasMaxLength(50);

        builder.HasIndex(c => c.Codigo).IsUnique();

        builder.Property(c => c.Titulo)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(c => c.Descricao)
            .HasMaxLength(2000);

        builder.Property(c => c.Visibilidade)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(20);

        builder.Property(c => c.Status)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(20);

        builder.Property(c => c.DataPublicacao);

        builder.Property(c => c.DataExpiracao)
            .IsRequired();

        builder.Property(c => c.Observacoes)
            .HasMaxLength(2000);

        builder.Property(c => c.DataCriacao)
            .IsRequired();

        builder.Property(c => c.DataAtualizacao);

        builder.HasOne(c => c.EmpresaCompradora)
            .WithMany()
            .HasForeignKey(c => c.EmpresaCompradoraId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(c => c.Itens)
            .WithOne()
            .HasForeignKey(i => i.CotacaoId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(c => c.FornecedoresConvidados)
            .WithMany()
            .UsingEntity<Dictionary<string, object>>(
                "CotacaoFornecedorConvidado",
                j => j.HasOne<Empresa>().WithMany().HasForeignKey("FornecedorId"),
                j => j.HasOne<Cotacao>().WithMany().HasForeignKey("CotacaoId"));

        builder.HasIndex(c => c.Status);
        builder.HasIndex(c => c.Visibilidade);
        builder.HasIndex(c => c.DataExpiracao);
    }
}
