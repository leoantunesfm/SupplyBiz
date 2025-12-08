using SupplyBiz.Domain.Entities;

namespace SupplyBiz.Domain.Interfaces;

/// <summary>
/// Interface específica para repositório de Produto.
/// </summary>
public interface IProdutoRepository : IRepository<Produto>
{
    Task<Produto?> ObterPorCodigoAsync(string codigo, CancellationToken cancellationToken = default);
    Task<IEnumerable<Produto>> ObterPorCategoriaAsync(string categoria, CancellationToken cancellationToken = default);
    Task<IEnumerable<Produto>> ObterAtivosAsync(CancellationToken cancellationToken = default);
}
