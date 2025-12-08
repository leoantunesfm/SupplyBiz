using SupplyBiz.Application.DTOs;
using SupplyBiz.Domain.Entities;

namespace SupplyBiz.Application.Mappers;

/// <summary>
/// Mapper para conversão entre Proposta e seus DTOs.
/// </summary>
public static class PropostaMapper
{
    public static PropostaDto ToDto(Proposta proposta)
    {
        return new PropostaDto(
            proposta.Id,
            proposta.Codigo,
            proposta.CotacaoId,
            proposta.Cotacao?.Codigo ?? string.Empty,
            proposta.EmpresaFornecedoraId,
            proposta.EmpresaFornecedora?.NomeFantasia ?? string.Empty,
            proposta.Status.ToString(),
            proposta.DataCriacao,
            proposta.DataEnvio,
            proposta.ValidadeDias,
            proposta.CondicoesComerciais,
            proposta.Observacoes,
            proposta.CalcularValorTotal().Valor,
            proposta.Itens.Select(ItemPropostaMapper.ToDto));
    }

    public static PropostaResumoDto ToResumoDto(Proposta proposta)
    {
        return new PropostaResumoDto(
            proposta.Id,
            proposta.Codigo,
            proposta.EmpresaFornecedora?.NomeFantasia ?? string.Empty,
            proposta.Status.ToString(),
            proposta.DataEnvio,
            proposta.CalcularValorTotal().Valor,
            proposta.Itens.Count);
    }

    public static IEnumerable<PropostaResumoDto> ToResumoDto(IEnumerable<Proposta> propostas)
    {
        return propostas.Select(ToResumoDto);
    }
}

/// <summary>
/// Mapper para conversão entre ItemProposta e seus DTOs.
/// </summary>
public static class ItemPropostaMapper
{
    public static ItemPropostaDto ToDto(ItemProposta item)
    {
        return new ItemPropostaDto(
            item.Id,
            item.ItemCotacaoId,
            item.ItemCotacao?.Produto?.Nome ?? string.Empty,
            item.PrecoUnitario.Valor,
            item.Quantidade,
            item.PrazoEntregaDias,
            item.Observacao,
            item.CalcularValorTotal().Valor);
    }
}
