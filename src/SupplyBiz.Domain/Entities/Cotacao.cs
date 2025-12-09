using SupplyBiz.Domain.Common;
using SupplyBiz.Domain.Enums;

namespace SupplyBiz.Domain.Entities;

public class Cotacao : Entity
{
    public string Codigo { get; private set; }
    public string Titulo { get; private set; }
    public string? Descricao { get; private set; }
    public Guid EmpresaCompradoraId { get; private set; }
    public Empresa EmpresaCompradora { get; private set; } = null!;
    public TipoVisibilidadeCotacao Visibilidade { get; private set; }
    public StatusCotacao Status { get; private set; }
    public DateTime DataPublicacao { get; private set; }
    public DateTime DataExpiracao { get; private set; }
    public string? Observacoes { get; private set; }

    private readonly List<ItemCotacao> _itens = [];
    public IReadOnlyCollection<ItemCotacao> Itens => _itens.AsReadOnly();

    private readonly List<Empresa> _fornecedoresConvidados = [];
    public IReadOnlyCollection<Empresa> FornecedoresConvidados => _fornecedoresConvidados.AsReadOnly();

    private Cotacao() : base()
    {
        Codigo = string.Empty;
        Titulo = string.Empty;
    }

    public static Cotacao Criar(CotacaoParametros parametros)
    {
        ValidarParametros(parametros);

        return new Cotacao
        {
            Codigo = GerarCodigo(),
            Titulo = parametros.Titulo,
            Descricao = parametros.Descricao,
            EmpresaCompradoraId = parametros.EmpresaCompradora.Id,
            EmpresaCompradora = parametros.EmpresaCompradora,
            Visibilidade = parametros.Visibilidade,
            Status = StatusCotacao.Rascunho,
            DataExpiracao = parametros.DataExpiracao,
            Observacoes = parametros.Observacoes
        };
    }

    public void AdicionarItem(ItemCotacao item)
    {
        ValidarAlteracaoPermitida();

        if (item.CotacaoId != Id)
            throw new InvalidOperationException("Item pertence a outra cotacao.");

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

    public void ConvidarFornecedor(Empresa fornecedor)
    {
        ValidarConviteFornecedor(fornecedor);

        if (_fornecedoresConvidados.Contains(fornecedor))
            return;

        _fornecedoresConvidados.Add(fornecedor);
        DataAtualizacao = DateTime.UtcNow;
    }

    public void RemoverFornecedorConvidado(Guid fornecedorId)
    {
        ValidarAlteracaoPermitida();

        var fornecedor = _fornecedoresConvidados.FirstOrDefault(f => f.Id == fornecedorId);

        if (fornecedor is null)
            return;

        _fornecedoresConvidados.Remove(fornecedor);
        DataAtualizacao = DateTime.UtcNow;
    }

    public void Publicar()
    {
        ValidarPublicacao();

        Status = StatusCotacao.Publicada;
        DataPublicacao = DateTime.UtcNow;
        DataAtualizacao = DateTime.UtcNow;
    }

    public void IniciarAnalise()
    {
        if (Status != StatusCotacao.Publicada)
            throw new InvalidOperationException("Apenas cotacoes publicadas podem entrar em analise.");

        Status = StatusCotacao.EmAnalise;
        DataAtualizacao = DateTime.UtcNow;
    }

    public void Finalizar()
    {
        if (Status != StatusCotacao.EmAnalise)
            throw new InvalidOperationException("Apenas cotacoes em analise podem ser finalizadas.");

        Status = StatusCotacao.Finalizada;
        DataAtualizacao = DateTime.UtcNow;
    }

    public void Cancelar()
    {
        if (Status == StatusCotacao.Finalizada)
            throw new InvalidOperationException("Cotacoes finalizadas nao podem ser canceladas.");

        Status = StatusCotacao.Cancelada;
        DataAtualizacao = DateTime.UtcNow;
    }

    public bool EstaAberta() => Status == StatusCotacao.Publicada && DateTime.UtcNow < DataExpiracao;

    public bool EstaExpirada() => DateTime.UtcNow >= DataExpiracao;

    public bool EhPrivada() => Visibilidade == TipoVisibilidadeCotacao.Privada;

    public bool EhPublica() => Visibilidade == TipoVisibilidadeCotacao.Publica;

    public bool FornecedorPodeParticipar(Empresa fornecedor)
    {
        if (!EstaAberta())
            return false;

        if (!fornecedor.EhFornecedora())
            return false;

        if (EhPrivada())
            return _fornecedoresConvidados.Contains(fornecedor);

        return true;
    }

    private void ValidarAlteracaoPermitida()
    {
        if (Status != StatusCotacao.Rascunho)
            throw new InvalidOperationException("Alteracoes permitidas apenas em cotacoes em rascunho.");
    }

    private void ValidarConviteFornecedor(Empresa fornecedor)
    {
        ValidarAlteracaoPermitida();

        if (!fornecedor.EhFornecedora())
            throw new InvalidOperationException("Empresa deve ter papel de fornecedora.");

        if (fornecedor.Id == EmpresaCompradoraId)
            throw new InvalidOperationException("Empresa compradora nao pode ser convidada.");
    }

    private void ValidarPublicacao()
    {
        if (Status != StatusCotacao.Rascunho)
            throw new InvalidOperationException("Apenas cotacoes em rascunho podem ser publicadas.");

        if (!_itens.Any())
            throw new InvalidOperationException("Cotacao deve ter ao menos um item.");

        if (DataExpiracao <= DateTime.UtcNow)
            throw new InvalidOperationException("Data de expiracao deve ser futura.");

        if (EhPrivada() && !_fornecedoresConvidados.Any())
            throw new InvalidOperationException("Cotacoes privadas devem ter fornecedores convidados.");
    }

    private static void ValidarParametros(CotacaoParametros parametros)
    {
        if (string.IsNullOrWhiteSpace(parametros.Titulo))
            throw new ArgumentException("Titulo e obrigatorio.");

        if (parametros.EmpresaCompradora is null)
            throw new ArgumentException("Empresa compradora e obrigatoria.");

        if (!parametros.EmpresaCompradora.EhCompradora())
            throw new ArgumentException("Empresa deve ter papel de compradora.");

        if (parametros.DataExpiracao <= DateTime.UtcNow)
            throw new ArgumentException("Data de expiracao deve ser futura.");
    }

    private static string GerarCodigo()
    {
        return $"COT-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString()[..8].ToUpperInvariant()}";
    }
}

public record CotacaoParametros(
    string Titulo,
    string? Descricao,
    Empresa EmpresaCompradora,
    TipoVisibilidadeCotacao Visibilidade,
    DateTime DataExpiracao,
    string? Observacoes);
