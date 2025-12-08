namespace SupplyBiz.Domain.Interfaces;

/// <summary>
/// Interface para Unit of Work.
/// Garante transações atômicas entre múltiplos repositórios.
/// 
/// Princípio SOLID aplicado: DIP (Dependency Inversion)
/// - Abstração que permite gerenciamento de transações sem acoplamento a ORM específico.
/// </summary>
public interface IUnitOfWork : IDisposable
{
    IEmpresaRepository Empresas { get; }
    IProdutoRepository Produtos { get; }
    ICotacaoRepository Cotacoes { get; }
    IPropostaRepository Propostas { get; }

    Task<int> CommitAsync(CancellationToken cancellationToken = default);
    Task RollbackAsync(CancellationToken cancellationToken = default);
}
