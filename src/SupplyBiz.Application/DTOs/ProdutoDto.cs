namespace SupplyBiz.Application.DTOs;

/// <summary>
/// DTO para transferência de dados de Produto.
/// </summary>
public record ProdutoDto(
    Guid Id,
    string Codigo,
    string Nome,
    string Descricao,
    string UnidadeMedida,
    string? Categoria,
    bool Ativo);

/// <summary>
/// DTO para criação de Produto.
/// </summary>
public record CriarProdutoDto(
    string Codigo,
    string Nome,
    string Descricao,
    string UnidadeMedida,
    string? Categoria);

/// <summary>
/// DTO para atualização de Produto.
/// </summary>
public record AtualizarProdutoDto(
    string Codigo,
    string Nome,
    string Descricao,
    string UnidadeMedida,
    string? Categoria);
