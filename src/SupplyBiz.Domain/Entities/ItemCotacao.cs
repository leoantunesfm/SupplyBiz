using SupplyBiz.Domain.Common;
using SupplyBiz.Domain.ValueObjects;

namespace SupplyBiz.Domain.Entities;

/// <summary>
/// Entidade que representa um item dentro de uma cotação.
/// Contém produto, quantidade e especificações.
/// </summary>
public class ItemCotacao : Entity
{
    public Guid CotacaoId { get; private set; }
    public Guid ProdutoId { get; private set; }
    public Produto Produto { get; private set; } = null!;
    public decimal Quantidade { get; private set; }
    public string? Especificacao { get; private set; }
    public Dinheiro? PrecoEstimado { get; private set; }

    private ItemCotacao() : base() { }

    public static ItemCotacao Criar(ItemCotacaoParametros parametros)
    {
        ValidarParametros(parametros);

        return new ItemCotacao
        {
            CotacaoId = parametros.CotacaoId,
            ProdutoId = parametros.ProdutoId,
            Produto = parametros.Produto,
            Quantidade = parametros.Quantidade,
            Especificacao = parametros.Especificacao,
            PrecoEstimado = parametros.PrecoEstimado
        };
    }

    public void AtualizarQuantidade(decimal quantidade)
    {
        if (quantidade <= 0)
            throw new ArgumentException("Quantidade deve ser maior que zero.");

        Quantidade = quantidade;
        DataAtualizacao = DateTime.UtcNow;
    }

    public void DefinirEspecificacao(string especificacao)
    {
        Especificacao = especificacao;
        DataAtualizacao = DateTime.UtcNow;
    }

    public void DefinirPrecoEstimado(Dinheiro preco)
    {
        PrecoEstimado = preco;
        DataAtualizacao = DateTime.UtcNow;
    }

    private static void ValidarParametros(ItemCotacaoParametros parametros)
    {
        if (parametros.CotacaoId == Guid.Empty)
            throw new ArgumentException("Id da cotação é obrigatório.");

        if (parametros.Produto is null)
            throw new ArgumentException("Produto é obrigatório.");

        if (parametros.Quantidade <= 0)
            throw new ArgumentException("Quantidade deve ser maior que zero.");
    }
}

/// <summary>
/// Record para agrupar parâmetros de criação de ItemCotacao.
/// </summary>
public record ItemCotacaoParametros(
    Guid CotacaoId,
    Guid ProdutoId,
    Produto Produto,
    decimal Quantidade,
    string? Especificacao,
    Dinheiro? PrecoEstimado);
