using SupplyBiz.Domain.Entities;
using SupplyBiz.Domain.Enums;

namespace SupplyBiz.Domain.Interfaces;

/// <summary>
/// Interface específica para repositório de Proposta.
/// </summary>
public interface IPropostaRepository : IRepository<Proposta>
{
    Task<Proposta?> ObterPorCodigoAsync(string codigo, CancellationToken cancellationToken = default);
    Task<Proposta?> ObterComItensAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IEnumerable<Proposta>> ObterPorCotacaoAsync(Guid cotacaoId, CancellationToken cancellationToken = default);
    Task<IEnumerable<Proposta>> ObterPorFornecedorAsync(Guid fornecedorId, CancellationToken cancellationToken = default);
    Task<IEnumerable<Proposta>> ObterPorStatusAsync(StatusProposta status, CancellationToken cancellationToken = default);
    Task<Proposta?> ObterPropostaVencedoraAsync(Guid cotacaoId, CancellationToken cancellationToken = default);
}
