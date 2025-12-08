using SupplyBiz.Domain.Entities;

namespace SupplyBiz.Domain.Interfaces;

/// <summary>
/// Interface específica para repositório de Empresa.
/// Estende a interface base com operações específicas do domínio.
/// </summary>
public interface IEmpresaRepository : IRepository<Empresa>
{
    Task<Empresa?> ObterPorCnpjAsync(string cnpj, CancellationToken cancellationToken = default);
    Task<IEnumerable<Empresa>> ObterFornecedoresAtivosAsync(CancellationToken cancellationToken = default);
    Task<IEnumerable<Empresa>> ObterCompradoresAtivosAsync(CancellationToken cancellationToken = default);
    Task<IEnumerable<Empresa>> ObterFornecedoresHomologadosAsync(Guid empresaCompradoraId, CancellationToken cancellationToken = default);
}
