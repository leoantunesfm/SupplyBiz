using SupplyBiz.Application.Common;
using SupplyBiz.Application.DTOs;
using SupplyBiz.Domain.Enums;

namespace SupplyBiz.Application.Interfaces;

/// <summary>
/// Interface do serviço de Cotação.
/// 
/// Princípio SOLID aplicado: SRP (Single Responsibility)
/// - Responsabilidade única: orquestrar operações relacionadas a Cotações.
/// </summary>
public interface ICotacaoService
{
    Task<Result<CotacaoDto>> ObterPorIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<CotacaoDto>> ObterPorCodigoAsync(string codigo, CancellationToken cancellationToken = default);
    Task<Result<IEnumerable<CotacaoResumoDto>>> ObterPorEmpresaAsync(Guid empresaId, CancellationToken cancellationToken = default);
    Task<Result<IEnumerable<CotacaoResumoDto>>> ObterPorStatusAsync(StatusCotacao status, CancellationToken cancellationToken = default);
    Task<Result<IEnumerable<CotacaoResumoDto>>> ObterPublicasAbertasAsync(CancellationToken cancellationToken = default);
    Task<Result<IEnumerable<CotacaoResumoDto>>> ObterDisponiveisParaFornecedorAsync(Guid fornecedorId, CancellationToken cancellationToken = default);
    Task<Result<CotacaoDto>> CriarAsync(CriarCotacaoDto dto, CancellationToken cancellationToken = default);
    Task<Result> AdicionarItemAsync(Guid cotacaoId, AdicionarItemCotacaoDto dto, CancellationToken cancellationToken = default);
    Task<Result> RemoverItemAsync(Guid cotacaoId, Guid itemId, CancellationToken cancellationToken = default);
    Task<Result> ConvidarFornecedorAsync(Guid cotacaoId, ConvidarFornecedorDto dto, CancellationToken cancellationToken = default);
    Task<Result> RemoverFornecedorConvidadoAsync(Guid cotacaoId, Guid fornecedorId, CancellationToken cancellationToken = default);
    Task<Result> PublicarAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result> IniciarAnaliseAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result> FinalizarAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result> CancelarAsync(Guid id, CancellationToken cancellationToken = default);
}
