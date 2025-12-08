using SupplyBiz.Application.DTOs;
using SupplyBiz.Domain.Entities;

namespace SupplyBiz.Application.Mappers;

/// <summary>
/// Mapper para conversão entre Produto e seus DTOs.
/// </summary>
public static class ProdutoMapper
{
    public static ProdutoDto ToDto(Produto produto)
    {
        return new ProdutoDto(
            produto.Id,
            produto.Codigo,
            produto.Nome,
            produto.Descricao,
            produto.UnidadeMedida,
            produto.Categoria,
            produto.Ativo);
    }

    public static IEnumerable<ProdutoDto> ToDto(IEnumerable<Produto> produtos)
    {
        return produtos.Select(ToDto);
    }

    public static ProdutoParametros ToParametros(CriarProdutoDto dto)
    {
        return new ProdutoParametros(
            dto.Codigo,
            dto.Nome,
            dto.Descricao,
            dto.UnidadeMedida,
            dto.Categoria);
    }

    public static ProdutoParametros ToParametros(AtualizarProdutoDto dto)
    {
        return new ProdutoParametros(
            dto.Codigo,
            dto.Nome,
            dto.Descricao,
            dto.UnidadeMedida,
            dto.Categoria);
    }
}
