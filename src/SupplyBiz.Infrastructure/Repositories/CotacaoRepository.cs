using Microsoft.EntityFrameworkCore;
using SupplyBiz.Domain.Entities;
using SupplyBiz.Domain.Enums;
using SupplyBiz.Domain.Interfaces;
using SupplyBiz.Infrastructure.Data;

namespace SupplyBiz.Infrastructure.Repositories;

/// <summary>
/// Implementação do repositório de Cotação.
/// </summary>
public class CotacaoRepository : Repository<Cotacao>, ICotacaoRepository
{
    public CotacaoRepository(SupplyBizDbContext context) : base(context)
    {
    }

    public async Task<Cotacao?> ObterPorCodigoAsync(string codigo, CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Include(c => c.EmpresaCompradora)
            .Include(c => c.Itens)
                .ThenInclude(i => i.Produto)
            .FirstOrDefaultAsync(c => c.Codigo == codigo, cancellationToken);
    }

    public async Task<Cotacao?> ObterComItensAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Include(c => c.EmpresaCompradora)
            .Include(c => c.Itens)
                .ThenInclude(i => i.Produto)
            .Include(c => c.FornecedoresConvidados)
            .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);
    }

    public async Task<IEnumerable<Cotacao>> ObterPorEmpresaCompradoraAsync(Guid empresaId, CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Include(c => c.EmpresaCompradora)
            .Include(c => c.Itens)
            .Where(c => c.EmpresaCompradoraId == empresaId)
            .OrderByDescending(c => c.DataCriacao)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Cotacao>> ObterPorStatusAsync(StatusCotacao status, CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Include(c => c.EmpresaCompradora)
            .Include(c => c.Itens)
            .Where(c => c.Status == status)
            .OrderByDescending(c => c.DataCriacao)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Cotacao>> ObterPublicasAbertasAsync(CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Include(c => c.EmpresaCompradora)
            .Include(c => c.Itens)
            .Where(c => c.Visibilidade == TipoVisibilidadeCotacao.Publica
                     && c.Status == StatusCotacao.Publicada
                     && c.DataExpiracao > DateTime.UtcNow)
            .OrderBy(c => c.DataExpiracao)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Cotacao>> ObterPorFornecedorConvidadoAsync(Guid fornecedorId, CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Include(c => c.EmpresaCompradora)
            .Include(c => c.Itens)
            .Include(c => c.FornecedoresConvidados)
            .Where(c => c.FornecedoresConvidados.Any(f => f.Id == fornecedorId)
                     && c.Status == StatusCotacao.Publicada
                     && c.DataExpiracao > DateTime.UtcNow)
            .OrderBy(c => c.DataExpiracao)
            .ToListAsync(cancellationToken);
    }
}
