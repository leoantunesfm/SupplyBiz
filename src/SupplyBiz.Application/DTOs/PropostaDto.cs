namespace SupplyBiz.Application.DTOs;

/// <summary>
/// DTO para transferência de dados de Proposta.
/// </summary>
public record PropostaDto(
    Guid Id,
    string Codigo,
    Guid CotacaoId,
    string CotacaoCodigo,
    Guid EmpresaFornecedoraId,
    string EmpresaFornecedoraNome,
    string Status,
    DateTime DataCriacao,
    DateTime? DataEnvio,
    int ValidadeDias,
    string? CondicoesComerciais,
    string? Observacoes,
    decimal ValorTotal,
    IEnumerable<ItemPropostaDto> Itens);

/// <summary>
/// DTO para criação de Proposta.
/// </summary>
public record CriarPropostaDto(
    Guid CotacaoId,
    Guid EmpresaFornecedoraId,
    int ValidadeDias,
    string? CondicoesComerciais,
    string? Observacoes);

/// <summary>
/// DTO resumido de Proposta para listagens.
/// </summary>
public record PropostaResumoDto(
    Guid Id,
    string Codigo,
    string EmpresaFornecedoraNome,
    string Status,
    DateTime? DataEnvio,
    decimal ValorTotal,
    int QuantidadeItens);

/// <summary>
/// DTO para Item de Proposta.
/// </summary>
public record ItemPropostaDto(
    Guid Id,
    Guid ItemCotacaoId,
    string ProdutoNome,
    decimal PrecoUnitario,
    decimal Quantidade,
    int PrazoEntregaDias,
    string? Observacao,
    decimal ValorTotal);

/// <summary>
/// DTO para adicionar Item à Proposta.
/// </summary>
public record AdicionarItemPropostaDto(
    Guid ItemCotacaoId,
    decimal PrecoUnitario,
    decimal Quantidade,
    int PrazoEntregaDias,
    string? Observacao);
