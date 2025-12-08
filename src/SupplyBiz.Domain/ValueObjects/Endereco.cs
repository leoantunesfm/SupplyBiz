using SupplyBiz.Domain.Common;

namespace SupplyBiz.Domain.ValueObjects;

/// <summary>
/// Value Object que representa um endereço completo.
/// </summary>
public sealed class Endereco : ValueObject
{
    public string Logradouro { get; }
    public string Numero { get; }
    public string? Complemento { get; }
    public string Bairro { get; }
    public string Cidade { get; }
    public string Estado { get; }
    public string Cep { get; }

    private Endereco(
        string logradouro,
        string numero,
        string? complemento,
        string bairro,
        string cidade,
        string estado,
        string cep)
    {
        Logradouro = logradouro;
        Numero = numero;
        Complemento = complemento;
        Bairro = bairro;
        Cidade = cidade;
        Estado = estado;
        Cep = cep;
    }

    public static Endereco Criar(EnderecoParametros parametros)
    {
        ValidarParametros(parametros);

        return new Endereco(
            parametros.Logradouro,
            parametros.Numero,
            parametros.Complemento,
            parametros.Bairro,
            parametros.Cidade,
            parametros.Estado,
            ExtrairDigitos(parametros.Cep));
    }

    private static void ValidarParametros(EnderecoParametros parametros)
    {
        if (string.IsNullOrWhiteSpace(parametros.Logradouro))
            throw new ArgumentException("Logradouro é obrigatório.");

        if (string.IsNullOrWhiteSpace(parametros.Cidade))
            throw new ArgumentException("Cidade é obrigatória.");

        if (string.IsNullOrWhiteSpace(parametros.Estado))
            throw new ArgumentException("Estado é obrigatório.");

        var cepDigitos = ExtrairDigitos(parametros.Cep);
        if (cepDigitos.Length != 8)
            throw new ArgumentException("CEP inválido.");
    }

    private static string ExtrairDigitos(string valor)
    {
        return new string(valor.Where(char.IsDigit).ToArray());
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Logradouro;
        yield return Numero;
        yield return Complemento;
        yield return Bairro;
        yield return Cidade;
        yield return Estado;
        yield return Cep;
    }
}

/// <summary>
/// Record para agrupar parâmetros de criação de Endereço.
/// Aplicação do Clean Code: máximo 2 parâmetros por função.
/// </summary>
public record EnderecoParametros(
    string Logradouro,
    string Numero,
    string? Complemento,
    string Bairro,
    string Cidade,
    string Estado,
    string Cep);
