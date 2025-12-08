using SupplyBiz.Domain.Entities;
using SupplyBiz.Domain.Enums;

namespace SupplyBiz.Domain.Interfaces;

/// <summary>
/// Interface específica para repositório de Cotação.
/// Estende a interface base com operações específicas do contexto de cotações.
/// </summary>
public interface ICotacaoRepository : IRepository<Cotacao>
{
    Task<Cotacao?> ObterPorCodigoAsync(string codigo, CancellationToken cancellationToken = default);
    Task<Cotacao?> ObterComItensAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IEnumerable<Cotacao>> ObterPorEmpresaCompradoraAsync(Guid empresaId, CancellationToken cancellationToken = default);
    Task<IEnumerable<Cotacao>> ObterPorStatusAsync(StatusCotacao status, CancellationToken cancellationToken = default);
    Task<IEnumerable<Cotacao>> ObterPublicasAbertasAsync(CancellationToken cancellationToken = default);
    Task<IEnumerable<Cotacao>> ObterPorFornecedorConvidadoAsync(Guid fornecedorId, CancellationToken cancellationToken = default);
}
