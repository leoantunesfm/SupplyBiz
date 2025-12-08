using Microsoft.EntityFrameworkCore;
using SupplyBiz.Domain.Entities;
using SupplyBiz.Domain.Enums;
using SupplyBiz.Domain.Interfaces;
using SupplyBiz.Infrastructure.Data;

namespace SupplyBiz.Infrastructure.Repositories;

/// <summary>
/// Implementação do repositório de Proposta.
/// </summary>
public class PropostaRepository : Repository<Proposta>, IPropostaRepository
{
    public PropostaRepository(SupplyBizDbContext context) : base(context)
    {
    }

    public async Task<Proposta?> ObterPorCodigoAsync(string codigo, CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Include(p => p.Cotacao)
            .Include(p => p.EmpresaFornecedora)
            .Include(p => p.Itens)
                .ThenInclude(i => i.ItemCotacao)
                    .ThenInclude(ic => ic.Produto)
            .FirstOrDefaultAsync(p => p.Codigo == codigo, cancellationToken);
    }

    public async Task<Proposta?> ObterComItensAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Include(p => p.Cotacao)
            .Include(p => p.EmpresaFornecedora)
            .Include(p => p.Itens)
                .ThenInclude(i => i.ItemCotacao)
                    .ThenInclude(ic => ic.Produto)
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
    }

    public async Task<IEnumerable<Proposta>> ObterPorCotacaoAsync(Guid cotacaoId, CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Include(p => p.EmpresaFornecedora)
            .Include(p => p.Itens)
            .Where(p => p.CotacaoId == cotacaoId)
            .OrderByDescending(p => p.DataCriacao)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Proposta>> ObterPorFornecedorAsync(Guid fornecedorId, CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Include(p => p.Cotacao)
            .Include(p => p.Itens)
            .Where(p => p.EmpresaFornecedoraId == fornecedorId)
            .OrderByDescending(p => p.DataCriacao)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Proposta>> ObterPorStatusAsync(StatusProposta status, CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Include(p => p.Cotacao)
            .Include(p => p.EmpresaFornecedora)
            .Include(p => p.Itens)
            .Where(p => p.Status == status)
            .OrderByDescending(p => p.DataCriacao)
            .ToListAsync(cancellationToken);
    }

    public async Task<Proposta?> ObterPropostaVencedoraAsync(Guid cotacaoId, CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Include(p => p.EmpresaFornecedora)
            .Include(p => p.Itens)
            .FirstOrDefaultAsync(p => p.CotacaoId == cotacaoId
                                   && p.Status == StatusProposta.Aceita, cancellationToken);
    }
}
