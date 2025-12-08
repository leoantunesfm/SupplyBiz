using System.Linq.Expressions;
using SupplyBiz.Domain.Entities;
using SupplyBiz.Domain.Enums;

namespace SupplyBiz.Domain.Specifications;

/// <summary>
/// Specification que verifica se uma proposta pode ser aceita.
/// 
/// Padrão GoF Comportamental: Specification
/// Aplicação: Encapsula as regras de aceitação de proposta.
/// </summary>
public sealed class PropostaAceitavelSpecification : Specification<Proposta>
{
    public override Expression<Func<Proposta, bool>> ToExpression()
    {
        return proposta =>
            proposta.Status == StatusProposta.Enviada &&
            proposta.DataEnvio != null &&
            proposta.DataEnvio.Value.AddDays(proposta.ValidadeDias) > DateTime.UtcNow;
    }
}

/// <summary>
/// Specification que verifica se uma proposta pertence a uma cotação específica.
/// </summary>
public sealed class PropostaPorCotacaoSpecification : Specification<Proposta>
{
    private readonly Guid _cotacaoId;

    public PropostaPorCotacaoSpecification(Guid cotacaoId)
    {
        _cotacaoId = cotacaoId;
    }

    public override Expression<Func<Proposta, bool>> ToExpression()
    {
        return proposta => proposta.CotacaoId == _cotacaoId;
    }
}

/// <summary>
/// Specification que verifica se uma proposta pertence a um fornecedor específico.
/// </summary>
public sealed class PropostaPorFornecedorSpecification : Specification<Proposta>
{
    private readonly Guid _fornecedorId;

    public PropostaPorFornecedorSpecification(Guid fornecedorId)
    {
        _fornecedorId = fornecedorId;
    }

    public override Expression<Func<Proposta, bool>> ToExpression()
    {
        return proposta => proposta.EmpresaFornecedoraId == _fornecedorId;
    }
}

/// <summary>
/// Specification que verifica se uma proposta possui um determinado status.
/// </summary>
public sealed class PropostaPorStatusSpecification : Specification<Proposta>
{
    private readonly StatusProposta _status;

    public PropostaPorStatusSpecification(StatusProposta status)
    {
        _status = status;
    }

    public override Expression<Func<Proposta, bool>> ToExpression()
    {
        return proposta => proposta.Status == _status;
    }
}
