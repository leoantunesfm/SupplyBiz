using SupplyBiz.Domain.Entities;
using SupplyBiz.Domain.Enums;
using SupplyBiz.Domain.ValueObjects;

namespace SupplyBiz.Domain.Factories;

/// <summary>
/// Interface para factory de Cotação.
/// 
/// Padrão GoF Criacional: Factory Method
/// Objetivo: Encapsular a criação de objetos complexos, permitindo flexibilidade
/// na instanciação e garantindo consistência nas regras de criação.
/// 
/// Princípio SOLID aplicado: DIP (Dependency Inversion)
/// - Clientes dependem da abstração IFactory, não da implementação concreta.
/// </summary>
public interface ICotacaoFactory
{
    Cotacao CriarCotacaoPrivada(CriarCotacaoParametros parametros);
    Cotacao CriarCotacaoPublica(CriarCotacaoParametros parametros);
}

/// <summary>
/// Record para parâmetros de criação de cotação via factory.
/// Aplicação do Clean Code: máximo 2 parâmetros por função.
/// </summary>
public record CriarCotacaoParametros(
    string Titulo,
    string? Descricao,
    Empresa EmpresaCompradora,
    DateTime DataExpiracao,
    string? Observacoes);

/// <summary>
/// Implementação da factory de Cotação.
/// 
/// Padrão GoF Criacional: Factory Method
/// Aplicação: Centraliza a criação de cotações com diferentes visibilidades,
/// garantindo consistência e facilitando extensão para novos tipos.
/// </summary>
public class CotacaoFactory : ICotacaoFactory
{
    /// <summary>
    /// Cria uma cotação privada (visível apenas para fornecedores selecionados).
    /// </summary>
    public Cotacao CriarCotacaoPrivada(CriarCotacaoParametros parametros)
    {
        ValidarParametros(parametros);

        return Cotacao.Criar(new CotacaoParametros(
            parametros.Titulo,
            parametros.Descricao,
            parametros.EmpresaCompradora,
            TipoVisibilidadeCotacao.Privada,
            parametros.DataExpiracao,
            parametros.Observacoes));
    }

    /// <summary>
    /// Cria uma cotação pública (visível para todos os fornecedores elegíveis).
    /// </summary>
    public Cotacao CriarCotacaoPublica(CriarCotacaoParametros parametros)
    {
        ValidarParametros(parametros);

        return Cotacao.Criar(new CotacaoParametros(
            parametros.Titulo,
            parametros.Descricao,
            parametros.EmpresaCompradora,
            TipoVisibilidadeCotacao.Publica,
            parametros.DataExpiracao,
            parametros.Observacoes));
    }

    private static void ValidarParametros(CriarCotacaoParametros parametros)
    {
        if (parametros is null)
            throw new ArgumentNullException(nameof(parametros));

        if (!parametros.EmpresaCompradora.EhCompradora())
            throw new InvalidOperationException("Empresa deve ter papel de compradora.");
    }
}
