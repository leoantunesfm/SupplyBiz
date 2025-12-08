using Microsoft.EntityFrameworkCore;
using SupplyBiz.Domain.Entities;

namespace SupplyBiz.Infrastructure.Data;

/// <summary>
/// DbContext principal da aplicação.
/// Gerencia as entidades e o mapeamento para o banco de dados.
/// 
/// Princípio SOLID aplicado: SRP (Single Responsibility)
/// - Responsabilidade única de gerenciar a persistência de dados.
/// </summary>
public class SupplyBizDbContext : DbContext
{
    public DbSet<Empresa> Empresas => Set<Empresa>();
    public DbSet<Produto> Produtos => Set<Produto>();
    public DbSet<Cotacao> Cotacoes => Set<Cotacao>();
    public DbSet<ItemCotacao> ItensCotacao => Set<ItemCotacao>();
    public DbSet<Proposta> Propostas => Set<Proposta>();
    public DbSet<ItemProposta> ItensProposta => Set<ItemProposta>();

    public SupplyBizDbContext(DbContextOptions<SupplyBizDbContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(typeof(SupplyBizDbContext).Assembly);
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        AtualizarDataModificacao();
        return base.SaveChangesAsync(cancellationToken);
    }

    private void AtualizarDataModificacao()
    {
        var entries = ChangeTracker.Entries()
            .Where(e => e.State == EntityState.Modified);

        foreach (var entry in entries)
        {
            entry.Property("DataAtualizacao").CurrentValue = DateTime.UtcNow;
        }
    }
}
