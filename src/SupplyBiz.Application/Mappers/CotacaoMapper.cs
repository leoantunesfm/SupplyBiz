using SupplyBiz.Application.DTOs;
using SupplyBiz.Domain.Entities;

namespace SupplyBiz.Application.Mappers;

/// <summary>
/// Mapper para conversão entre Cotação e seus DTOs.
/// </summary>
public static class CotacaoMapper
{
    public static CotacaoDto ToDto(Cotacao cotacao)
    {
        return new CotacaoDto(
            cotacao.Id,
            cotacao.Codigo,
            cotacao.Titulo,
            cotacao.Descricao,
            cotacao.EmpresaCompradoraId,
            cotacao.EmpresaCompradora?.NomeFantasia ?? string.Empty,
            cotacao.Visibilidade.ToString(),
            cotacao.Status.ToString(),
            cotacao.DataCriacao,
            cotacao.DataPublicacao == default ? null : cotacao.DataPublicacao,
            cotacao.DataExpiracao,
            cotacao.Observacoes,
            cotacao.Itens.Select(ItemCotacaoMapper.ToDto));
    }

    public static CotacaoResumoDto ToResumoDto(Cotacao cotacao)
    {
        return new CotacaoResumoDto(
            cotacao.Id,
            cotacao.Codigo,
            cotacao.Titulo,
            cotacao.EmpresaCompradora?.NomeFantasia ?? string.Empty,
            cotacao.Status.ToString(),
            cotacao.Visibilidade.ToString(),
            cotacao.DataExpiracao,
            cotacao.Itens.Count);
    }

    public static IEnumerable<CotacaoResumoDto> ToResumoDto(IEnumerable<Cotacao> cotacoes)
    {
        return cotacoes.Select(ToResumoDto);
    }
}

/// <summary>
/// Mapper para conversão entre ItemCotacao e seus DTOs.
/// </summary>
public static class ItemCotacaoMapper
{
    public static ItemCotacaoDto ToDto(ItemCotacao item)
    {
        return new ItemCotacaoDto(
            item.Id,
            item.ProdutoId,
            item.Produto?.Nome ?? string.Empty,
            item.Produto?.Codigo ?? string.Empty,
            item.Quantidade,
            item.Produto?.UnidadeMedida ?? string.Empty,
            item.Especificacao,
            item.PrecoEstimado?.Valor);
    }
}
