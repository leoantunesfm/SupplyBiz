using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SupplyBiz.Domain.Entities;

namespace SupplyBiz.Infrastructure.Data.Configurations;

/// <summary>
/// Configuração de mapeamento EF para Produto.
/// </summary>
public class ProdutoConfiguration : IEntityTypeConfiguration<Produto>
{
    public void Configure(EntityTypeBuilder<Produto> builder)
    {
        builder.ToTable("Produtos");

        builder.HasKey(p => p.Id);

        builder.Property(p => p.Codigo)
            .IsRequired()
            .HasMaxLength(50);

        builder.HasIndex(p => p.Codigo).IsUnique();

        builder.Property(p => p.Nome)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(p => p.Descricao)
            .HasMaxLength(1000);

        builder.Property(p => p.UnidadeMedida)
            .IsRequired()
            .HasMaxLength(20);

        builder.Property(p => p.Categoria)
            .HasMaxLength(100);

        builder.Property(p => p.Ativo)
            .IsRequired();

        builder.Property(p => p.DataCriacao)
            .IsRequired();

        builder.Property(p => p.DataAtualizacao);

        builder.HasIndex(p => p.Categoria);
    }
}
