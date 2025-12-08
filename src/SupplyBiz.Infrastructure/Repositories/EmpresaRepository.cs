using Microsoft.EntityFrameworkCore;
using SupplyBiz.Domain.Entities;
using SupplyBiz.Domain.Enums;
using SupplyBiz.Domain.Interfaces;
using SupplyBiz.Infrastructure.Data;

namespace SupplyBiz.Infrastructure.Repositories;

/// <summary>
/// Implementação do repositório de Empresa.
/// </summary>
public class EmpresaRepository : Repository<Empresa>, IEmpresaRepository
{
    public EmpresaRepository(SupplyBizDbContext context) : base(context)
    {
    }

    public async Task<Empresa?> ObterPorCnpjAsync(string cnpj, CancellationToken cancellationToken = default)
    {
        var cnpjLimpo = new string(cnpj.Where(char.IsDigit).ToArray());

        return await DbSet
            .FirstOrDefaultAsync(e => e.Cnpj.Numero == cnpjLimpo, cancellationToken);
    }

    public async Task<IEnumerable<Empresa>> ObterFornecedoresAtivosAsync(CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Where(e => e.Ativa && e.Papeis.Contains(PapelEmpresa.Fornecedora))
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Empresa>> ObterCompradoresAtivosAsync(CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Where(e => e.Ativa && e.Papeis.Contains(PapelEmpresa.Compradora))
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Empresa>> ObterFornecedoresHomologadosAsync(Guid empresaCompradoraId, CancellationToken cancellationToken = default)
    {
        var empresa = await DbSet
            .Include(e => e.FornecedoresHomologados)
            .FirstOrDefaultAsync(e => e.Id == empresaCompradoraId, cancellationToken);

        return empresa?.FornecedoresHomologados ?? [];
    }
}
