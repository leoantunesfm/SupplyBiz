using SupplyBiz.Application.Common;
using SupplyBiz.Application.DTOs;
using SupplyBiz.Domain.Enums;

namespace SupplyBiz.Application.Interfaces;

/// <summary>
/// Interface do serviço de Empresa.
/// 
/// Princípio SOLID aplicado: ISP (Interface Segregation)
/// - Interface específica para operações de Empresa, sem métodos desnecessários.
/// 
/// Princípio SOLID aplicado: DIP (Dependency Inversion)
/// - Controllers e outros consumidores dependem desta abstração.
/// </summary>
public interface IEmpresaService
{
    Task<Result<EmpresaDto>> ObterPorIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<EmpresaDto>> ObterPorCnpjAsync(string cnpj, CancellationToken cancellationToken = default);
    Task<Result<IEnumerable<EmpresaDto>>> ObterTodosAsync(CancellationToken cancellationToken = default);
    Task<Result<IEnumerable<EmpresaDto>>> ObterFornecedoresAtivosAsync(CancellationToken cancellationToken = default);
    Task<Result<IEnumerable<EmpresaDto>>> ObterCompradoresAtivosAsync(CancellationToken cancellationToken = default);
    Task<Result<EmpresaDto>> CriarAsync(CriarEmpresaDto dto, CancellationToken cancellationToken = default);
    Task<Result<EmpresaDto>> AtualizarAsync(Guid id, AtualizarEmpresaDto dto, CancellationToken cancellationToken = default);
    Task<Result> AdicionarPapelAsync(Guid id, PapelEmpresa papel, CancellationToken cancellationToken = default);
    Task<Result> RemoverPapelAsync(Guid id, PapelEmpresa papel, CancellationToken cancellationToken = default);
    Task<Result> DefinirEnderecoAsync(Guid id, EnderecoDto endereco, CancellationToken cancellationToken = default);
    Task<Result> HomologarFornecedorAsync(Guid compradoraId, Guid fornecedorId, CancellationToken cancellationToken = default);
    Task<Result> DesativarAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result> AtivarAsync(Guid id, CancellationToken cancellationToken = default);
}
