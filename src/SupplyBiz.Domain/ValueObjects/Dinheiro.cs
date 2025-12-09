using SupplyBiz.Domain.Common;

namespace SupplyBiz.Domain.ValueObjects;

public sealed class Dinheiro : ValueObject
{
    public decimal Valor { get; }
    public string Moeda { get; }

    private Dinheiro(decimal valor, string moeda)
    {
        Valor = valor;
        Moeda = moeda;
    }

    public static Dinheiro Criar(decimal valor, string moeda = "BRL")
    {
        if (valor < 0)
            throw new ArgumentException("Valor nao pode ser negativo.", nameof(valor));

        if (string.IsNullOrWhiteSpace(moeda))
            throw new ArgumentException("Moeda e obrigatoria.", nameof(moeda));

        return new Dinheiro(Math.Round(valor, 2), moeda.ToUpperInvariant());
    }

    public static Dinheiro Zero(string moeda = "BRL") => new(0, moeda);

    public Dinheiro Adicionar(Dinheiro outro)
    {
        ValidarMesmaMoeda(outro);
        return new Dinheiro(Valor + outro.Valor, Moeda);
    }

    public Dinheiro Subtrair(Dinheiro outro)
    {
        ValidarMesmaMoeda(outro);
        return new Dinheiro(Valor - outro.Valor, Moeda);
    }

    public Dinheiro Multiplicar(decimal fator)
    {
        return new Dinheiro(Math.Round(Valor * fator, 2), Moeda);
    }

    private void ValidarMesmaMoeda(Dinheiro outro)
    {
        if (Moeda != outro.Moeda)
            throw new InvalidOperationException("Operacao invalida entre moedas diferentes.");
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Valor;
        yield return Moeda;
    }

    public override string ToString() => $"{Moeda} {Valor:N2}";
}
