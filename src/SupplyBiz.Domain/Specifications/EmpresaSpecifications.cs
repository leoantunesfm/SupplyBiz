using System.Linq.Expressions;
using SupplyBiz.Domain.Entities;
using SupplyBiz.Domain.Enums;

namespace SupplyBiz.Domain.Specifications;

/// <summary>
/// Specification que verifica se um fornecedor está habilitado para participar de cotações.
/// 
/// Padrão GoF Comportamental: Specification
/// Aplicação: Encapsula as regras de habilitação de fornecedor.
/// 
/// Regras verificadas:
/// - Empresa deve estar ativa
/// - Empresa deve ter papel de Fornecedora
/// </summary>
public sealed class FornecedorHabilitadoSpecification : Specification<Empresa>
{
    public override Expression<Func<Empresa, bool>> ToExpression()
    {
        return empresa =>
            empresa.Ativa &&
            empresa.Papeis.Contains(PapelEmpresa.Fornecedora);
    }
}

/// <summary>
/// Specification que verifica se uma empresa é compradora ativa.
/// </summary>
public sealed class CompradoraAtivaSpecification : Specification<Empresa>
{
    public override Expression<Func<Empresa, bool>> ToExpression()
    {
        return empresa =>
            empresa.Ativa &&
            empresa.Papeis.Contains(PapelEmpresa.Compradora);
    }
}

/// <summary>
/// Specification que verifica se uma empresa está ativa.
/// </summary>
public sealed class EmpresaAtivaSpecification : Specification<Empresa>
{
    public override Expression<Func<Empresa, bool>> ToExpression()
    {
        return empresa => empresa.Ativa;
    }
}
