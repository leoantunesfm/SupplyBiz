using System.Linq.Expressions;
using SupplyBiz.Domain.Entities;
using SupplyBiz.Domain.Enums;

namespace SupplyBiz.Domain.Specifications;

/// <summary>
/// Specification que verifica se uma cotação está elegível para receber propostas.
/// 
/// Padrão GoF Comportamental: Specification
/// Aplicação: Encapsula as regras de elegibilidade de cotação em objeto reutilizável.
/// 
/// Regras verificadas:
/// - Cotação deve estar publicada
/// - Data de expiração não pode ter passado
/// </summary>
public sealed class CotacaoElegivelParaPropostaSpecification : Specification<Cotacao>
{
    public override Expression<Func<Cotacao, bool>> ToExpression()
    {
        return cotacao =>
            cotacao.Status == StatusCotacao.Publicada &&
            cotacao.DataExpiracao > DateTime.UtcNow;
    }
}

/// <summary>
/// Specification que verifica se uma cotação é pública.
/// </summary>
public sealed class CotacaoPublicaSpecification : Specification<Cotacao>
{
    public override Expression<Func<Cotacao, bool>> ToExpression()
    {
        return cotacao => cotacao.Visibilidade == TipoVisibilidadeCotacao.Publica;
    }
}

/// <summary>
/// Specification que verifica se uma cotação é privada.
/// </summary>
public sealed class CotacaoPrivadaSpecification : Specification<Cotacao>
{
    public override Expression<Func<Cotacao, bool>> ToExpression()
    {
        return cotacao => cotacao.Visibilidade == TipoVisibilidadeCotacao.Privada;
    }
}

/// <summary>
/// Specification que verifica se uma cotação pertence a uma empresa específica.
/// </summary>
public sealed class CotacaoPorEmpresaSpecification : Specification<Cotacao>
{
    private readonly Guid _empresaId;

    public CotacaoPorEmpresaSpecification(Guid empresaId)
    {
        _empresaId = empresaId;
    }

    public override Expression<Func<Cotacao, bool>> ToExpression()
    {
        return cotacao => cotacao.EmpresaCompradoraId == _empresaId;
    }
}

/// <summary>
/// Specification que verifica se uma cotação possui um determinado status.
/// </summary>
public sealed class CotacaoPorStatusSpecification : Specification<Cotacao>
{
    private readonly StatusCotacao _status;

    public CotacaoPorStatusSpecification(StatusCotacao status)
    {
        _status = status;
    }

    public override Expression<Func<Cotacao, bool>> ToExpression()
    {
        return cotacao => cotacao.Status == _status;
    }
}

/// <summary>
/// Specification que verifica se uma cotação está próxima de expirar.
/// </summary>
public sealed class CotacaoProximaExpiracaoSpecification : Specification<Cotacao>
{
    private readonly int _diasAntecedencia;

    public CotacaoProximaExpiracaoSpecification(int diasAntecedencia = 3)
    {
        _diasAntecedencia = diasAntecedencia;
    }

    public override Expression<Func<Cotacao, bool>> ToExpression()
    {
        var dataLimite = DateTime.UtcNow.AddDays(_diasAntecedencia);
        return cotacao =>
            cotacao.Status == StatusCotacao.Publicada &&
            cotacao.DataExpiracao <= dataLimite &&
            cotacao.DataExpiracao > DateTime.UtcNow;
    }
}
