using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SupplyBiz.Domain.Entities;

namespace SupplyBiz.Infrastructure.Data.Configurations;

/// <summary>
/// Configuração de mapeamento EF para ItemProposta.
/// </summary>
public class ItemPropostaConfiguration : IEntityTypeConfiguration<ItemProposta>
{
    public void Configure(EntityTypeBuilder<ItemProposta> builder)
    {
        builder.ToTable("ItensProposta");

        builder.HasKey(i => i.Id);

        builder.Property(i => i.PropostaId)
            .IsRequired();

        builder.Property(i => i.ItemCotacaoId)
            .IsRequired();

        builder.OwnsOne(i => i.PrecoUnitario, preco =>
        {
            preco.Property(p => p.Valor)
                .HasColumnName("PrecoUnitario")
                .IsRequired()
                .HasPrecision(18, 2);

            preco.Property(p => p.Moeda)
                .HasColumnName("PrecoUnitarioMoeda")
                .IsRequired()
                .HasMaxLength(3);
        });

        builder.Property(i => i.Quantidade)
            .IsRequired()
            .HasPrecision(18, 4);

        builder.Property(i => i.PrazoEntregaDias)
            .IsRequired();

        builder.Property(i => i.Observacao)
            .HasMaxLength(1000);

        builder.Property(i => i.DataCriacao)
            .IsRequired();

        builder.Property(i => i.DataAtualizacao);

        builder.HasOne(i => i.ItemCotacao)
            .WithMany()
            .HasForeignKey(i => i.ItemCotacaoId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(i => i.PropostaId);
    }
}
