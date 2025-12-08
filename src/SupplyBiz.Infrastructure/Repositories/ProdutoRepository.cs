using Microsoft.EntityFrameworkCore;
using SupplyBiz.Domain.Entities;
using SupplyBiz.Domain.Interfaces;
using SupplyBiz.Infrastructure.Data;

namespace SupplyBiz.Infrastructure.Repositories;

/// <summary>
/// Implementação do repositório de Produto.
/// </summary>
public class ProdutoRepository : Repository<Produto>, IProdutoRepository
{
    public ProdutoRepository(SupplyBizDbContext context) : base(context)
    {
    }

    public async Task<Produto?> ObterPorCodigoAsync(string codigo, CancellationToken cancellationToken = default)
    {
        return await DbSet
            .FirstOrDefaultAsync(p => p.Codigo == codigo, cancellationToken);
    }

    public async Task<IEnumerable<Produto>> ObterPorCategoriaAsync(string categoria, CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Where(p => p.Categoria == categoria)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Produto>> ObterAtivosAsync(CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Where(p => p.Ativo)
            .ToListAsync(cancellationToken);
    }
}
