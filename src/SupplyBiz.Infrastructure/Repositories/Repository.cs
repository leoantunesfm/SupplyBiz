using Microsoft.EntityFrameworkCore;
using SupplyBiz.Domain.Common;
using SupplyBiz.Domain.Interfaces;
using SupplyBiz.Infrastructure.Data;

namespace SupplyBiz.Infrastructure.Repositories;

/// <summary>
/// Implementação base de repositório.
/// 
/// Princípio SOLID aplicado: DIP (Dependency Inversion)
/// - Implementa as interfaces definidas no Domain.
/// 
/// Padrão GoF Estrutural: Adapter (variação)
/// - Adapta o DbContext do EF para as interfaces do Domain.
/// </summary>
/// <typeparam name="T">Tipo da entidade</typeparam>
public class Repository<T> : IRepository<T> where T : Entity
{
    protected readonly SupplyBizDbContext Context;
    protected readonly DbSet<T> DbSet;

    public Repository(SupplyBizDbContext context)
    {
        Context = context;
        DbSet = context.Set<T>();
    }

    public virtual async Task<T?> ObterPorIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await DbSet.FindAsync([id], cancellationToken);
    }

    public virtual async Task<IEnumerable<T>> ObterTodosAsync(CancellationToken cancellationToken = default)
    {
        return await DbSet.ToListAsync(cancellationToken);
    }

    public virtual async Task<bool> ExisteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await DbSet.AnyAsync(e => e.Id == id, cancellationToken);
    }

    public virtual async Task<T> AdicionarAsync(T entidade, CancellationToken cancellationToken = default)
    {
        await DbSet.AddAsync(entidade, cancellationToken);
        return entidade;
    }

    public virtual Task AtualizarAsync(T entidade, CancellationToken cancellationToken = default)
    {
        Context.Entry(entidade).State = EntityState.Modified;
        return Task.CompletedTask;
    }

    public virtual Task RemoverAsync(T entidade, CancellationToken cancellationToken = default)
    {
        DbSet.Remove(entidade);
        return Task.CompletedTask;
    }
}
