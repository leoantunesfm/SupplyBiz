using SupplyBiz.Domain.Enums;

namespace SupplyBiz.Application.DTOs;

/// <summary>
/// DTO para transferência de dados de Cotação.
/// </summary>
public record CotacaoDto(
    Guid Id,
    string Codigo,
    string Titulo,
    string? Descricao,
    Guid EmpresaCompradoraId,
    string EmpresaCompradoraNome,
    string Visibilidade,
    string Status,
    DateTime DataCriacao,
    DateTime? DataPublicacao,
    DateTime DataExpiracao,
    string? Observacoes,
    IEnumerable<ItemCotacaoDto> Itens);

/// <summary>
/// DTO para criação de Cotação.
/// </summary>
public record CriarCotacaoDto(
    string Titulo,
    string? Descricao,
    Guid EmpresaCompradoraId,
    TipoVisibilidadeCotacao Visibilidade,
    DateTime DataExpiracao,
    string? Observacoes);

/// <summary>
/// DTO resumido de Cotação para listagens.
/// </summary>
public record CotacaoResumoDto(
    Guid Id,
    string Codigo,
    string Titulo,
    string EmpresaCompradoraNome,
    string Status,
    string Visibilidade,
    DateTime DataExpiracao,
    int QuantidadeItens);

/// <summary>
/// DTO para Item de Cotação.
/// </summary>
public record ItemCotacaoDto(
    Guid Id,
    Guid ProdutoId,
    string ProdutoNome,
    string ProdutoCodigo,
    decimal Quantidade,
    string UnidadeMedida,
    string? Especificacao,
    decimal? PrecoEstimado);

/// <summary>
/// DTO para adicionar Item à Cotação.
/// </summary>
public record AdicionarItemCotacaoDto(
    Guid ProdutoId,
    decimal Quantidade,
    string? Especificacao,
    decimal? PrecoEstimado);

/// <summary>
/// DTO para convidar Fornecedor para Cotação privada.
/// </summary>
public record ConvidarFornecedorDto(Guid FornecedorId);
