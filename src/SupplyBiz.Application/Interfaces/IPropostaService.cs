using SupplyBiz.Application.Common;
using SupplyBiz.Application.DTOs;
using SupplyBiz.Domain.Enums;

namespace SupplyBiz.Application.Interfaces;

/// <summary>
/// Interface do serviço de Proposta.
/// </summary>
public interface IPropostaService
{
    Task<Result<PropostaDto>> ObterPorIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<PropostaDto>> ObterPorCodigoAsync(string codigo, CancellationToken cancellationToken = default);
    Task<Result<IEnumerable<PropostaResumoDto>>> ObterPorCotacaoAsync(Guid cotacaoId, CancellationToken cancellationToken = default);
    Task<Result<IEnumerable<PropostaResumoDto>>> ObterPorFornecedorAsync(Guid fornecedorId, CancellationToken cancellationToken = default);
    Task<Result<PropostaDto>> CriarAsync(CriarPropostaDto dto, CancellationToken cancellationToken = default);
    Task<Result> AdicionarItemAsync(Guid propostaId, AdicionarItemPropostaDto dto, CancellationToken cancellationToken = default);
    Task<Result> RemoverItemAsync(Guid propostaId, Guid itemId, CancellationToken cancellationToken = default);
    Task<Result> EnviarAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result> AceitarAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result> RecusarAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result> CancelarAsync(Guid id, CancellationToken cancellationToken = default);
}
