using SupplyBiz.Domain.Common;

namespace SupplyBiz.Domain.Entities;

public class Produto : Entity
{
    public string Codigo { get; private set; }
    public string Nome { get; private set; }
    public string Descricao { get; private set; }
    public string UnidadeMedida { get; private set; }
    public string? Categoria { get; private set; }
    public bool Ativo { get; private set; }

    private Produto() : base()
    {
        Codigo = string.Empty;
        Nome = string.Empty;
        Descricao = string.Empty;
        UnidadeMedida = string.Empty;
    }

    public static Produto Criar(ProdutoParametros parametros)
    {
        ValidarParametros(parametros);

        return new Produto
        {
            Codigo = parametros.Codigo,
            Nome = parametros.Nome,
            Descricao = parametros.Descricao,
            UnidadeMedida = parametros.UnidadeMedida,
            Categoria = parametros.Categoria,
            Ativo = true
        };
    }

    public void Atualizar(ProdutoParametros parametros)
    {
        ValidarParametros(parametros);

        Codigo = parametros.Codigo;
        Nome = parametros.Nome;
        Descricao = parametros.Descricao;
        UnidadeMedida = parametros.UnidadeMedida;
        Categoria = parametros.Categoria;
        DataAtualizacao = DateTime.UtcNow;
    }

    public void Desativar()
    {
        Ativo = false;
        DataAtualizacao = DateTime.UtcNow;
    }

    public void Ativar()
    {
        Ativo = true;
        DataAtualizacao = DateTime.UtcNow;
    }

    private static void ValidarParametros(ProdutoParametros parametros)
    {
        if (string.IsNullOrWhiteSpace(parametros.Codigo))
            throw new ArgumentException("Codigo e obrigatorio.");

        if (string.IsNullOrWhiteSpace(parametros.Nome))
            throw new ArgumentException("Nome e obrigatorio.");

        if (string.IsNullOrWhiteSpace(parametros.UnidadeMedida))
            throw new ArgumentException("Unidade de medida e obrigatoria.");
    }
}

public record ProdutoParametros(
    string Codigo,
    string Nome,
    string Descricao,
    string UnidadeMedida,
    string? Categoria);
