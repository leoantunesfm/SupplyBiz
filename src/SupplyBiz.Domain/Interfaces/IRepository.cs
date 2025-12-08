using SupplyBiz.Domain.Common;

namespace SupplyBiz.Domain.Interfaces;

/// <summary>
/// Interface base para repositórios de leitura.
/// 
/// Princípio SOLID aplicado: ISP (Interface Segregation)
/// - Interfaces separadas para leitura e escrita permitem
///   implementações específicas e clientes que dependem apenas do necessário.
/// </summary>
/// <typeparam name="T">Tipo da entidade</typeparam>
public interface IReadRepository<T> where T : Entity
{
    Task<T?> ObterPorIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IEnumerable<T>> ObterTodosAsync(CancellationToken cancellationToken = default);
    Task<bool> ExisteAsync(Guid id, CancellationToken cancellationToken = default);
}

/// <summary>
/// Interface base para repositórios de escrita.
/// 
/// Princípio SOLID aplicado: ISP (Interface Segregation)
/// - Separação de responsabilidades de escrita.
/// </summary>
/// <typeparam name="T">Tipo da entidade</typeparam>
public interface IWriteRepository<T> where T : Entity
{
    Task<T> AdicionarAsync(T entidade, CancellationToken cancellationToken = default);
    Task AtualizarAsync(T entidade, CancellationToken cancellationToken = default);
    Task RemoverAsync(T entidade, CancellationToken cancellationToken = default);
}

/// <summary>
/// Interface completa de repositório combinando leitura e escrita.
/// 
/// Princípio SOLID aplicado: DIP (Dependency Inversion)
/// - Camadas superiores dependem desta abstração, não de implementações concretas.
/// </summary>
/// <typeparam name="T">Tipo da entidade</typeparam>
public interface IRepository<T> : IReadRepository<T>, IWriteRepository<T> where T : Entity
{
}
