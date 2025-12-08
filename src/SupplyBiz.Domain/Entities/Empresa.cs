using SupplyBiz.Domain.Common;
using SupplyBiz.Domain.Enums;
using SupplyBiz.Domain.ValueObjects;

namespace SupplyBiz.Domain.Entities;

/// <summary>
/// Entidade central que representa uma organização na plataforma.
/// Pode atuar como Compradora, Fornecedora ou ambos.
/// 
/// Princípio SOLID aplicado: SRP (Single Responsibility)
/// - Responsabilidade única: gerenciar dados e papéis da empresa.
/// </summary>
public class Empresa : Entity
{
    public string RazaoSocial { get; private set; }
    public string NomeFantasia { get; private set; }
    public Cnpj Cnpj { get; private set; }
    public Endereco? Endereco { get; private set; }
    public string? Telefone { get; private set; }
    public string? Email { get; private set; }
    public bool Ativa { get; private set; }

    private readonly List<PapelEmpresa> _papeis = [];
    public IReadOnlyCollection<PapelEmpresa> Papeis => _papeis.AsReadOnly();

    private readonly List<Empresa> _fornecedoresHomologados = [];
    public IReadOnlyCollection<Empresa> FornecedoresHomologados => _fornecedoresHomologados.AsReadOnly();

    private Empresa() : base()
    {
        RazaoSocial = string.Empty;
        NomeFantasia = string.Empty;
        Cnpj = null!;
    }

    public static Empresa Criar(EmpresaParametros parametros)
    {
        ValidarParametros(parametros);

        var empresa = new Empresa
        {
            RazaoSocial = parametros.RazaoSocial,
            NomeFantasia = parametros.NomeFantasia,
            Cnpj = Cnpj.Criar(parametros.Cnpj),
            Telefone = parametros.Telefone,
            Email = parametros.Email,
            Ativa = true
        };

        return empresa;
    }

    public void DefinirEndereco(Endereco endereco)
    {
        Endereco = endereco ?? throw new ArgumentNullException(nameof(endereco));
        DataAtualizacao = DateTime.UtcNow;
    }

    public void AdicionarPapel(PapelEmpresa papel)
    {
        if (_papeis.Contains(papel))
            return;

        _papeis.Add(papel);
        DataAtualizacao = DateTime.UtcNow;
    }

    public void RemoverPapel(PapelEmpresa papel)
    {
        _papeis.Remove(papel);
        DataAtualizacao = DateTime.UtcNow;
    }

    public bool PossuiPapel(PapelEmpresa papel) => _papeis.Contains(papel);

    public bool EhCompradora() => PossuiPapel(PapelEmpresa.Compradora);

    public bool EhFornecedora() => PossuiPapel(PapelEmpresa.Fornecedora);

    public void HomologarFornecedor(Empresa fornecedor)
    {
        ValidarHomologacao(fornecedor);

        if (_fornecedoresHomologados.Contains(fornecedor))
            return;

        _fornecedoresHomologados.Add(fornecedor);
        DataAtualizacao = DateTime.UtcNow;
    }

    public void RemoverFornecedorHomologado(Empresa fornecedor)
    {
        _fornecedoresHomologados.Remove(fornecedor);
        DataAtualizacao = DateTime.UtcNow;
    }

    public bool FornecedorEstaHomologado(Empresa fornecedor)
    {
        return _fornecedoresHomologados.Contains(fornecedor);
    }

    public void Desativar()
    {
        Ativa = false;
        DataAtualizacao = DateTime.UtcNow;
    }

    public void Ativar()
    {
        Ativa = true;
        DataAtualizacao = DateTime.UtcNow;
    }

    private void ValidarHomologacao(Empresa fornecedor)
    {
        if (!EhCompradora())
            throw new InvalidOperationException("Apenas empresas compradoras podem homologar fornecedores.");

        if (!fornecedor.EhFornecedora())
            throw new InvalidOperationException("A empresa a ser homologada deve ter papel de fornecedora.");

        if (fornecedor.Id == Id)
            throw new InvalidOperationException("Uma empresa não pode se homologar.");
    }

    private static void ValidarParametros(EmpresaParametros parametros)
    {
        if (string.IsNullOrWhiteSpace(parametros.RazaoSocial))
            throw new ArgumentException("Razão social é obrigatória.");

        if (string.IsNullOrWhiteSpace(parametros.NomeFantasia))
            throw new ArgumentException("Nome fantasia é obrigatório.");

        if (string.IsNullOrWhiteSpace(parametros.Cnpj))
            throw new ArgumentException("CNPJ é obrigatório.");
    }
}

/// <summary>
/// Record para agrupar parâmetros de criação de Empresa.
/// Aplicação do Clean Code: máximo 2 parâmetros por função.
/// </summary>
public record EmpresaParametros(
    string RazaoSocial,
    string NomeFantasia,
    string Cnpj,
    string? Telefone,
    string? Email);
