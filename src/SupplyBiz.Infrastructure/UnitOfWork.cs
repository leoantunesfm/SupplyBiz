using SupplyBiz.Domain.Interfaces;
using SupplyBiz.Infrastructure.Data;
using SupplyBiz.Infrastructure.Repositories;

namespace SupplyBiz.Infrastructure;

/// <summary>
/// Implementação do Unit of Work.
/// Garante transações atômicas entre múltiplos repositórios.
/// 
/// Princípio SOLID aplicado: SRP (Single Responsibility)
/// - Responsabilidade única de gerenciar transações.
/// </summary>
public class UnitOfWork : IUnitOfWork
{
    private readonly SupplyBizDbContext _context;
    private IEmpresaRepository? _empresas;
    private IProdutoRepository? _produtos;
    private ICotacaoRepository? _cotacoes;
    private IPropostaRepository? _propostas;
    private bool _disposed;

    public UnitOfWork(SupplyBizDbContext context)
    {
        _context = context;
    }

    public IEmpresaRepository Empresas =>
        _empresas ??= new EmpresaRepository(_context);

    public IProdutoRepository Produtos =>
        _produtos ??= new ProdutoRepository(_context);

    public ICotacaoRepository Cotacoes =>
        _cotacoes ??= new CotacaoRepository(_context);

    public IPropostaRepository Propostas =>
        _propostas ??= new PropostaRepository(_context);

    public async Task<int> CommitAsync(CancellationToken cancellationToken = default)
    {
        return await _context.SaveChangesAsync(cancellationToken);
    }

    public Task RollbackAsync(CancellationToken cancellationToken = default)
    {
        _context.ChangeTracker.Clear();
        return Task.CompletedTask;
    }

    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    protected virtual void Dispose(bool disposing)
    {
        if (!_disposed && disposing)
        {
            _context.Dispose();
        }

        _disposed = true;
    }
}
