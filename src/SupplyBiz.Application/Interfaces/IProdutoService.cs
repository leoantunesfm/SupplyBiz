using SupplyBiz.Application.Common;
using SupplyBiz.Application.DTOs;

namespace SupplyBiz.Application.Interfaces;

/// <summary>
/// Interface do serviço de Produto.
/// </summary>
public interface IProdutoService
{
    Task<Result<ProdutoDto>> ObterPorIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<ProdutoDto>> ObterPorCodigoAsync(string codigo, CancellationToken cancellationToken = default);
    Task<Result<IEnumerable<ProdutoDto>>> ObterTodosAsync(CancellationToken cancellationToken = default);
    Task<Result<IEnumerable<ProdutoDto>>> ObterAtivosAsync(CancellationToken cancellationToken = default);
    Task<Result<IEnumerable<ProdutoDto>>> ObterPorCategoriaAsync(string categoria, CancellationToken cancellationToken = default);
    Task<Result<ProdutoDto>> CriarAsync(CriarProdutoDto dto, CancellationToken cancellationToken = default);
    Task<Result<ProdutoDto>> AtualizarAsync(Guid id, AtualizarProdutoDto dto, CancellationToken cancellationToken = default);
    Task<Result> DesativarAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result> AtivarAsync(Guid id, CancellationToken cancellationToken = default);
}
