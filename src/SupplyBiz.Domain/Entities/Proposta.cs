using SupplyBiz.Domain.Common;
using SupplyBiz.Domain.Enums;
using SupplyBiz.Domain.ValueObjects;

namespace SupplyBiz.Domain.Entities;

/// <summary>
/// Entidade que representa um item dentro de uma proposta.
/// Contém referência ao item da cotação com preço e prazo ofertados.
/// </summary>
public class ItemProposta : Entity
{
    public Guid PropostaId { get; private set; }
    public Guid ItemCotacaoId { get; private set; }
    public ItemCotacao ItemCotacao { get; private set; } = null!;
    public Dinheiro PrecoUnitario { get; private set; } = null!;
    public decimal Quantidade { get; private set; }
    public int PrazoEntregaDias { get; private set; }
    public string? Observacao { get; private set; }

    private ItemProposta() : base() { }

    public static ItemProposta Criar(ItemPropostaParametros parametros)
    {
        ValidarParametros(parametros);

        return new ItemProposta
        {
            PropostaId = parametros.PropostaId,
            ItemCotacaoId = parametros.ItemCotacao.Id,
            ItemCotacao = parametros.ItemCotacao,
            PrecoUnitario = parametros.PrecoUnitario,
            Quantidade = parametros.Quantidade,
            PrazoEntregaDias = parametros.PrazoEntregaDias,
            Observacao = parametros.Observacao
        };
    }

    public Dinheiro CalcularValorTotal()
    {
        return PrecoUnitario.Multiplicar(Quantidade);
    }

    public void AtualizarPreco(Dinheiro novoPreco)
    {
        if (novoPreco.Valor <= 0)
            throw new ArgumentException("Preço deve ser maior que zero.");

        PrecoUnitario = novoPreco;
        DataAtualizacao = DateTime.UtcNow;
    }

    private static void ValidarParametros(ItemPropostaParametros parametros)
    {
        if (parametros.PropostaId == Guid.Empty)
            throw new ArgumentException("Id da proposta é obrigatório.");

        if (parametros.ItemCotacao is null)
            throw new ArgumentException("Item da cotação é obrigatório.");

        if (parametros.PrecoUnitario.Valor <= 0)
            throw new ArgumentException("Preço unitário deve ser maior que zero.");

        if (parametros.Quantidade <= 0)
            throw new ArgumentException("Quantidade deve ser maior que zero.");

        if (parametros.PrazoEntregaDias <= 0)
            throw new ArgumentException("Prazo de entrega deve ser maior que zero.");
    }
}

/// <summary>
/// Record para agrupar parâmetros de criação de ItemProposta.
/// </summary>
public record ItemPropostaParametros(
    Guid PropostaId,
    ItemCotacao ItemCotacao,
    Dinheiro PrecoUnitario,
    decimal Quantidade,
    int PrazoEntregaDias,
    string? Observacao);

/// <summary>
/// Entidade agregadora que representa uma proposta comercial de um fornecedor.
/// Responde a uma cotação com itens, preços e condições comerciais.
/// 
/// Princípios SOLID aplicados:
/// - SRP: Responsabilidade única de gerenciar a proposta comercial.
/// </summary>
public class Proposta : Entity
{
    public string Codigo { get; private set; }
    public Guid CotacaoId { get; private set; }
    public Cotacao Cotacao { get; private set; } = null!;
    public Guid EmpresaFornecedoraId { get; private set; }
    public Empresa EmpresaFornecedora { get; private set; } = null!;
    public StatusProposta Status { get; private set; }
    public DateTime? DataEnvio { get; private set; }
    public int ValidadeDias { get; private set; }
    public string? CondicoesComerciais { get; private set; }
    public string? Observacoes { get; private set; }

    private readonly List<ItemProposta> _itens = [];
    public IReadOnlyCollection<ItemProposta> Itens => _itens.AsReadOnly();

    private Proposta() : base()
    {
        Codigo = string.Empty;
    }

    public static Proposta Criar(PropostaParametros parametros)
    {
        ValidarParametros(parametros);

        return new Proposta
        {
            Codigo = GerarCodigo(),
            CotacaoId = parametros.Cotacao.Id,
            Cotacao = parametros.Cotacao,
            EmpresaFornecedoraId = parametros.EmpresaFornecedora.Id,
            EmpresaFornecedora = parametros.EmpresaFornecedora,
            Status = StatusProposta.Pendente,
            ValidadeDias = parametros.ValidadeDias,
            CondicoesComerciais = parametros.CondicoesComerciais,
            Observacoes = parametros.Observacoes
        };
    }

    public void AdicionarItem(ItemProposta item)
    {
        ValidarAlteracaoPermitida();

        if (item.PropostaId != Id)
            throw new InvalidOperationException("Item pertence a outra proposta.");

        _itens.Add(item);
        DataAtualizacao = DateTime.UtcNow;
    }

    public void RemoverItem(Guid itemId)
    {
        ValidarAlteracaoPermitida();

        var item = _itens.FirstOrDefault(i => i.Id == itemId);

        if (item is null)
            return;

        _itens.Remove(item);
        DataAtualizacao = DateTime.UtcNow;
    }

    public void Enviar()
    {
        ValidarEnvio();

        Status = StatusProposta.Enviada;
        DataEnvio = DateTime.UtcNow;
        DataAtualizacao = DateTime.UtcNow;
    }

    public void Aceitar()
    {
        if (Status != StatusProposta.Enviada)
            throw new InvalidOperationException("Apenas propostas enviadas podem ser aceitas.");

        Status = StatusProposta.Aceita;
        DataAtualizacao = DateTime.UtcNow;
    }

    public void Recusar()
    {
        if (Status != StatusProposta.Enviada)
            throw new InvalidOperationException("Apenas propostas enviadas podem ser recusadas.");

        Status = StatusProposta.Recusada;
        DataAtualizacao = DateTime.UtcNow;
    }

    public void Cancelar()
    {
        if (Status == StatusProposta.Aceita)
            throw new InvalidOperationException("Propostas aceitas não podem ser canceladas.");

        Status = StatusProposta.Cancelada;
        DataAtualizacao = DateTime.UtcNow;
    }

    public Dinheiro CalcularValorTotal()
    {
        if (!_itens.Any())
            return Dinheiro.Zero();

        return _itens
            .Select(i => i.CalcularValorTotal())
            .Aggregate((a, b) => a.Adicionar(b));
    }

    public bool EstaValida()
    {
        if (DataEnvio is null)
            return false;

        return DateTime.UtcNow <= DataEnvio.Value.AddDays(ValidadeDias);
    }

    private void ValidarAlteracaoPermitida()
    {
        if (Status != StatusProposta.Pendente)
            throw new InvalidOperationException("Alterações permitidas apenas em propostas pendentes.");
    }

    private void ValidarEnvio()
    {
        if (Status != StatusProposta.Pendente)
            throw new InvalidOperationException("Apenas propostas pendentes podem ser enviadas.");

        if (!_itens.Any())
            throw new InvalidOperationException("Proposta deve ter ao menos um item.");

        if (!Cotacao.EstaAberta())
            throw new InvalidOperationException("Cotação não está aberta para propostas.");
    }

    private static void ValidarParametros(PropostaParametros parametros)
    {
        if (parametros.Cotacao is null)
            throw new ArgumentException("Cotação é obrigatória.");

        if (parametros.EmpresaFornecedora is null)
            throw new ArgumentException("Empresa fornecedora é obrigatória.");

        if (!parametros.EmpresaFornecedora.EhFornecedora())
            throw new ArgumentException("Empresa deve ter papel de fornecedora.");

        if (!parametros.Cotacao.FornecedorPodeParticipar(parametros.EmpresaFornecedora))
            throw new ArgumentException("Fornecedor não pode participar desta cotação.");

        if (parametros.ValidadeDias <= 0)
            throw new ArgumentException("Validade deve ser maior que zero dias.");
    }

    private static string GerarCodigo()
    {
        return $"PROP-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString()[..8].ToUpperInvariant()}";
    }
}

/// <summary>
/// Record para agrupar parâmetros de criação de Proposta.
/// Aplicação do Clean Code: máximo 2 parâmetros por função.
/// </summary>
public record PropostaParametros(
    Cotacao Cotacao,
    Empresa EmpresaFornecedora,
    int ValidadeDias,
    string? CondicoesComerciais,
    string? Observacoes);
