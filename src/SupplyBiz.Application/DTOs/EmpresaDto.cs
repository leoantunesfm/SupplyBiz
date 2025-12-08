namespace SupplyBiz.Application.DTOs;

/// <summary>
/// DTO para transferência de dados de Empresa.
/// Usado para entrada e saída de dados na API.
/// </summary>
public record EmpresaDto(
    Guid Id,
    string RazaoSocial,
    string NomeFantasia,
    string Cnpj,
    string? Telefone,
    string? Email,
    bool Ativa,
    IEnumerable<string> Papeis);

/// <summary>
/// DTO para criação de Empresa.
/// Aplicação do Clean Code: máximo 2 parâmetros por função usando record.
/// </summary>
public record CriarEmpresaDto(
    string RazaoSocial,
    string NomeFantasia,
    string Cnpj,
    string? Telefone,
    string? Email);

/// <summary>
/// DTO para atualização de Empresa.
/// </summary>
public record AtualizarEmpresaDto(
    string RazaoSocial,
    string NomeFantasia,
    string? Telefone,
    string? Email);

/// <summary>
/// DTO para endereço.
/// </summary>
public record EnderecoDto(
    string Logradouro,
    string Numero,
    string? Complemento,
    string Bairro,
    string Cidade,
    string Estado,
    string Cep);
