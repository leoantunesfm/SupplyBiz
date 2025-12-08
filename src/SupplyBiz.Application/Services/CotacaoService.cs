using SupplyBiz.Application.Common;
using SupplyBiz.Application.DTOs;
using SupplyBiz.Application.Interfaces;
using SupplyBiz.Application.Mappers;
using SupplyBiz.Domain.Entities;
using SupplyBiz.Domain.Enums;
using SupplyBiz.Domain.Factories;
using SupplyBiz.Domain.Interfaces;
using SupplyBiz.Domain.Specifications;
using SupplyBiz.Domain.ValueObjects;

namespace SupplyBiz.Application.Services;

/// <summary>
/// Implementação do serviço de Cotação.
/// 
/// Princípios SOLID aplicados:
/// - SRP: Responsabilidade única de orquestrar operações de Cotação.
/// - DIP: Depende de abstrações (IUnitOfWork, ICotacaoFactory).
/// - OCP: Extensível através de Specifications para regras de negócio.
/// 
/// Padrões GoF aplicados:
/// - Factory Method: Utiliza ICotacaoFactory para criação de cotações.
/// - Specification: Utiliza Specifications para verificar elegibilidade.
/// </summary>
public class CotacaoService : ICotacaoService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICotacaoFactory _cotacaoFactory;

    public CotacaoService(IUnitOfWork unitOfWork, ICotacaoFactory cotacaoFactory)
    {
        _unitOfWork = unitOfWork;
        _cotacaoFactory = cotacaoFactory;
    }

    public async Task<Result<CotacaoDto>> ObterPorIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var cotacao = await _unitOfWork.Cotacoes.ObterComItensAsync(id, cancellationToken);

        if (cotacao is null)
            return Result<CotacaoDto>.Failure("Cotação não encontrada.");

        return CotacaoMapper.ToDto(cotacao);
    }

    public async Task<Result<CotacaoDto>> ObterPorCodigoAsync(string codigo, CancellationToken cancellationToken = default)
    {
        var cotacao = await _unitOfWork.Cotacoes.ObterPorCodigoAsync(codigo, cancellationToken);

        if (cotacao is null)
            return Result<CotacaoDto>.Failure("Cotação não encontrada.");

        return CotacaoMapper.ToDto(cotacao);
    }

    public async Task<Result<IEnumerable<CotacaoResumoDto>>> ObterPorEmpresaAsync(Guid empresaId, CancellationToken cancellationToken = default)
    {
        var cotacoes = await _unitOfWork.Cotacoes.ObterPorEmpresaCompradoraAsync(empresaId, cancellationToken);
        return Result<IEnumerable<CotacaoResumoDto>>.Success(CotacaoMapper.ToResumoDto(cotacoes));
    }

    public async Task<Result<IEnumerable<CotacaoResumoDto>>> ObterPorStatusAsync(StatusCotacao status, CancellationToken cancellationToken = default)
    {
        var cotacoes = await _unitOfWork.Cotacoes.ObterPorStatusAsync(status, cancellationToken);
        return Result<IEnumerable<CotacaoResumoDto>>.Success(CotacaoMapper.ToResumoDto(cotacoes));
    }

    public async Task<Result<IEnumerable<CotacaoResumoDto>>> ObterPublicasAbertasAsync(CancellationToken cancellationToken = default)
    {
        var cotacoes = await _unitOfWork.Cotacoes.ObterPublicasAbertasAsync(cancellationToken);
        return Result<IEnumerable<CotacaoResumoDto>>.Success(CotacaoMapper.ToResumoDto(cotacoes));
    }

    public async Task<Result<IEnumerable<CotacaoResumoDto>>> ObterDisponiveisParaFornecedorAsync(Guid fornecedorId, CancellationToken cancellationToken = default)
    {
        var fornecedor = await _unitOfWork.Empresas.ObterPorIdAsync(fornecedorId, cancellationToken);

        if (fornecedor is null)
            return Result<IEnumerable<CotacaoResumoDto>>.Failure("Fornecedor não encontrado.");

        var cotacoesPrivadas = await _unitOfWork.Cotacoes.ObterPorFornecedorConvidadoAsync(fornecedorId, cancellationToken);
        var cotacoesPublicas = await _unitOfWork.Cotacoes.ObterPublicasAbertasAsync(cancellationToken);

        var spec = new CotacaoElegivelParaPropostaSpecification();
        var todasCotacoes = cotacoesPrivadas
            .Concat(cotacoesPublicas)
            .Where(c => spec.IsSatisfiedBy(c))
            .DistinctBy(c => c.Id);

        return Result<IEnumerable<CotacaoResumoDto>>.Success(CotacaoMapper.ToResumoDto(todasCotacoes));
    }

    public async Task<Result<CotacaoDto>> CriarAsync(CriarCotacaoDto dto, CancellationToken cancellationToken = default)
    {
        var empresa = await _unitOfWork.Empresas.ObterPorIdAsync(dto.EmpresaCompradoraId, cancellationToken);

        if (empresa is null)
            return Result<CotacaoDto>.Failure("Empresa compradora não encontrada.");

        try
        {
            var parametros = new CriarCotacaoParametros(
                dto.Titulo,
                dto.Descricao,
                empresa,
                dto.DataExpiracao,
                dto.Observacoes);

            var cotacao = dto.Visibilidade == TipoVisibilidadeCotacao.Privada
                ? _cotacaoFactory.CriarCotacaoPrivada(parametros)
                : _cotacaoFactory.CriarCotacaoPublica(parametros);

            await _unitOfWork.Cotacoes.AdicionarAsync(cotacao, cancellationToken);
            await _unitOfWork.CommitAsync(cancellationToken);

            return CotacaoMapper.ToDto(cotacao);
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
        {
            return Result<CotacaoDto>.Failure(ex.Message);
        }
    }

    public async Task<Result> AdicionarItemAsync(Guid cotacaoId, AdicionarItemCotacaoDto dto, CancellationToken cancellationToken = default)
    {
        var cotacao = await _unitOfWork.Cotacoes.ObterComItensAsync(cotacaoId, cancellationToken);

        if (cotacao is null)
            return Result.Failure("Cotação não encontrada.");

        var produto = await _unitOfWork.Produtos.ObterPorIdAsync(dto.ProdutoId, cancellationToken);

        if (produto is null)
            return Result.Failure("Produto não encontrado.");

        try
        {
            var parametros = new ItemCotacaoParametros(
                cotacao.Id,
                produto.Id,
                produto,
                dto.Quantidade,
                dto.Especificacao,
                dto.PrecoEstimado.HasValue ? Dinheiro.Criar(dto.PrecoEstimado.Value) : null);

            var item = ItemCotacao.Criar(parametros);
            cotacao.AdicionarItem(item);

            await _unitOfWork.Cotacoes.AtualizarAsync(cotacao, cancellationToken);
            await _unitOfWork.CommitAsync(cancellationToken);

            return Result.Success();
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
        {
            return Result.Failure(ex.Message);
        }
    }

    public async Task<Result> RemoverItemAsync(Guid cotacaoId, Guid itemId, CancellationToken cancellationToken = default)
    {
        var cotacao = await _unitOfWork.Cotacoes.ObterComItensAsync(cotacaoId, cancellationToken);

        if (cotacao is null)
            return Result.Failure("Cotação não encontrada.");

        try
        {
            cotacao.RemoverItem(itemId);

            await _unitOfWork.Cotacoes.AtualizarAsync(cotacao, cancellationToken);
            await _unitOfWork.CommitAsync(cancellationToken);

            return Result.Success();
        }
        catch (InvalidOperationException ex)
        {
            return Result.Failure(ex.Message);
        }
    }

    public async Task<Result> ConvidarFornecedorAsync(Guid cotacaoId, ConvidarFornecedorDto dto, CancellationToken cancellationToken = default)
    {
        var cotacao = await _unitOfWork.Cotacoes.ObterComItensAsync(cotacaoId, cancellationToken);

        if (cotacao is null)
            return Result.Failure("Cotação não encontrada.");

        var fornecedor = await _unitOfWork.Empresas.ObterPorIdAsync(dto.FornecedorId, cancellationToken);

        if (fornecedor is null)
            return Result.Failure("Fornecedor não encontrado.");

        try
        {
            cotacao.ConvidarFornecedor(fornecedor);

            await _unitOfWork.Cotacoes.AtualizarAsync(cotacao, cancellationToken);
            await _unitOfWork.CommitAsync(cancellationToken);

            return Result.Success();
        }
        catch (InvalidOperationException ex)
        {
            return Result.Failure(ex.Message);
        }
    }

    public async Task<Result> RemoverFornecedorConvidadoAsync(Guid cotacaoId, Guid fornecedorId, CancellationToken cancellationToken = default)
    {
        var cotacao = await _unitOfWork.Cotacoes.ObterComItensAsync(cotacaoId, cancellationToken);

        if (cotacao is null)
            return Result.Failure("Cotação não encontrada.");

        try
        {
            cotacao.RemoverFornecedorConvidado(fornecedorId);

            await _unitOfWork.Cotacoes.AtualizarAsync(cotacao, cancellationToken);
            await _unitOfWork.CommitAsync(cancellationToken);

            return Result.Success();
        }
        catch (InvalidOperationException ex)
        {
            return Result.Failure(ex.Message);
        }
    }

    public async Task<Result> PublicarAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var cotacao = await _unitOfWork.Cotacoes.ObterComItensAsync(id, cancellationToken);

        if (cotacao is null)
            return Result.Failure("Cotação não encontrada.");

        try
        {
            cotacao.Publicar();

            await _unitOfWork.Cotacoes.AtualizarAsync(cotacao, cancellationToken);
            await _unitOfWork.CommitAsync(cancellationToken);

            return Result.Success();
        }
        catch (InvalidOperationException ex)
        {
            return Result.Failure(ex.Message);
        }
    }

    public async Task<Result> IniciarAnaliseAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var cotacao = await _unitOfWork.Cotacoes.ObterPorIdAsync(id, cancellationToken);

        if (cotacao is null)
            return Result.Failure("Cotação não encontrada.");

        try
        {
            cotacao.IniciarAnalise();

            await _unitOfWork.Cotacoes.AtualizarAsync(cotacao, cancellationToken);
            await _unitOfWork.CommitAsync(cancellationToken);

            return Result.Success();
        }
        catch (InvalidOperationException ex)
        {
            return Result.Failure(ex.Message);
        }
    }

    public async Task<Result> FinalizarAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var cotacao = await _unitOfWork.Cotacoes.ObterPorIdAsync(id, cancellationToken);

        if (cotacao is null)
            return Result.Failure("Cotação não encontrada.");

        try
        {
            cotacao.Finalizar();

            await _unitOfWork.Cotacoes.AtualizarAsync(cotacao, cancellationToken);
            await _unitOfWork.CommitAsync(cancellationToken);

            return Result.Success();
        }
        catch (InvalidOperationException ex)
        {
            return Result.Failure(ex.Message);
        }
    }

    public async Task<Result> CancelarAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var cotacao = await _unitOfWork.Cotacoes.ObterPorIdAsync(id, cancellationToken);

        if (cotacao is null)
            return Result.Failure("Cotação não encontrada.");

        try
        {
            cotacao.Cancelar();

            await _unitOfWork.Cotacoes.AtualizarAsync(cotacao, cancellationToken);
            await _unitOfWork.CommitAsync(cancellationToken);

            return Result.Success();
        }
        catch (InvalidOperationException ex)
        {
            return Result.Failure(ex.Message);
        }
    }
}
