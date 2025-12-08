using SupplyBiz.Domain.Common;

namespace SupplyBiz.Domain.ValueObjects;

/// <summary>
/// Value Object que representa um CNPJ válido.
/// Encapsula validação e formatação.
/// </summary>
public sealed class Cnpj : ValueObject
{
    public string Numero { get; }

    private Cnpj(string numero)
    {
        Numero = numero;
    }

    public static Cnpj Criar(string numero)
    {
        var apenasDigitos = ExtrairDigitos(numero);

        if (!ValidarFormato(apenasDigitos))
            throw new ArgumentException("CNPJ inválido.", nameof(numero));

        return new Cnpj(apenasDigitos);
    }

    public string ObterFormatado()
    {
        return Convert.ToUInt64(Numero).ToString(@"00\.000\.000\/0000\-00");
    }

    private static string ExtrairDigitos(string valor)
    {
        return new string(valor.Where(char.IsDigit).ToArray());
    }

    private static bool ValidarFormato(string cnpj)
    {
        if (cnpj.Length != 14)
            return false;

        if (cnpj.Distinct().Count() == 1)
            return false;

        return ValidarDigitosVerificadores(cnpj);
    }

    private static bool ValidarDigitosVerificadores(string cnpj)
    {
        int[] multiplicador1 = [5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2];
        int[] multiplicador2 = [6, 5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2];

        var tempCnpj = cnpj[..12];
        var soma = tempCnpj.Select((c, i) => (c - '0') * multiplicador1[i]).Sum();
        var resto = soma % 11;
        var digito1 = resto < 2 ? 0 : 11 - resto;

        tempCnpj += digito1;
        soma = tempCnpj.Select((c, i) => (c - '0') * multiplicador2[i]).Sum();
        resto = soma % 11;
        var digito2 = resto < 2 ? 0 : 11 - resto;

        return cnpj.EndsWith($"{digito1}{digito2}");
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Numero;
    }
}
