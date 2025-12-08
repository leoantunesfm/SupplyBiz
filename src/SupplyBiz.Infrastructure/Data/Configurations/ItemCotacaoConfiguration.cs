using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SupplyBiz.Domain.Entities;

namespace SupplyBiz.Infrastructure.Data.Configurations;

/// <summary>
/// Configuração de mapeamento EF para ItemCotacao.
/// </summary>
public class ItemCotacaoConfiguration : IEntityTypeConfiguration<ItemCotacao>
{
    public void Configure(EntityTypeBuilder<ItemCotacao> builder)
    {
        builder.ToTable("ItensCotacao");

        builder.HasKey(i => i.Id);

        builder.Property(i => i.CotacaoId)
            .IsRequired();

        builder.Property(i => i.ProdutoId)
            .IsRequired();

        builder.Property(i => i.Quantidade)
            .IsRequired()
            .HasPrecision(18, 4);

        builder.Property(i => i.Especificacao)
            .HasMaxLength(1000);

        builder.OwnsOne(i => i.PrecoEstimado, preco =>
        {
            preco.Property(p => p.Valor)
                .HasColumnName("PrecoEstimado")
                .HasPrecision(18, 2);

            preco.Property(p => p.Moeda)
                .HasColumnName("PrecoEstimadoMoeda")
                .HasMaxLength(3);
        });

        builder.Property(i => i.DataCriacao)
            .IsRequired();

        builder.Property(i => i.DataAtualizacao);

        builder.HasOne(i => i.Produto)
            .WithMany()
            .HasForeignKey(i => i.ProdutoId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(i => i.CotacaoId);
    }
}
