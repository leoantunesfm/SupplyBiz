using SupplyBiz.Domain.Entities;
using SupplyBiz.Domain.Specifications;

namespace SupplyBiz.Domain.Factories;

/// <summary>
/// Interface para factory de Proposta.
/// 
/// Padrão GoF Criacional: Factory Method
/// Objetivo: Encapsular a criação de propostas com validações de elegibilidade.
/// </summary>
public interface IPropostaFactory
{
    Proposta CriarProposta(CriarPropostaParametros parametros);
}

/// <summary>
/// Record para parâmetros de criação de proposta via factory.
/// Aplicação do Clean Code: máximo 2 parâmetros por função.
/// </summary>
public record CriarPropostaParametros(
    Cotacao Cotacao,
    Empresa EmpresaFornecedora,
    int ValidadeDias,
    string? CondicoesComerciais,
    string? Observacoes);

/// <summary>
/// Implementação da factory de Proposta.
/// 
/// Padrão GoF Criacional: Factory Method
/// Aplicação: Centraliza a criação de propostas com validações de elegibilidade
/// utilizando Specifications para verificar regras de negócio.
/// </summary>
public class PropostaFactory : IPropostaFactory
{
    private readonly CotacaoElegivelParaPropostaSpecification _cotacaoElegivelSpec;
    private readonly FornecedorHabilitadoSpecification _fornecedorHabilitadoSpec;

    public PropostaFactory()
    {
        _cotacaoElegivelSpec = new CotacaoElegivelParaPropostaSpecification();
        _fornecedorHabilitadoSpec = new FornecedorHabilitadoSpecification();
    }

    /// <summary>
    /// Cria uma proposta validando elegibilidade da cotação e habilitação do fornecedor.
    /// Utiliza o padrão Specification para verificar regras de negócio.
    /// </summary>
    public Proposta CriarProposta(CriarPropostaParametros parametros)
    {
        ValidarParametros(parametros);
        ValidarElegibilidade(parametros);

        return Proposta.Criar(new PropostaParametros(
            parametros.Cotacao,
            parametros.EmpresaFornecedora,
            parametros.ValidadeDias,
            parametros.CondicoesComerciais,
            parametros.Observacoes));
    }

    private void ValidarElegibilidade(CriarPropostaParametros parametros)
    {
        if (!_cotacaoElegivelSpec.IsSatisfiedBy(parametros.Cotacao))
            throw new InvalidOperationException("Cotação não está elegível para receber propostas.");

        if (!_fornecedorHabilitadoSpec.IsSatisfiedBy(parametros.EmpresaFornecedora))
            throw new InvalidOperationException("Fornecedor não está habilitado.");
    }

    private static void ValidarParametros(CriarPropostaParametros parametros)
    {
        if (parametros is null)
            throw new ArgumentNullException(nameof(parametros));

        if (parametros.Cotacao is null)
            throw new ArgumentException("Cotação é obrigatória.");

        if (parametros.EmpresaFornecedora is null)
            throw new ArgumentException("Empresa fornecedora é obrigatória.");
    }
}
