using SupplyBiz.Application.Common;
using SupplyBiz.Application.DTOs;
using SupplyBiz.Application.Interfaces;
using SupplyBiz.Application.Mappers;
using SupplyBiz.Domain.Entities;
using SupplyBiz.Domain.Interfaces;

namespace SupplyBiz.Application.Services;

/// <summary>
/// Implementação do serviço de Produto.
/// 
/// Princípios SOLID aplicados:
/// - SRP: Responsabilidade única de orquestrar operações de Produto.
/// - DIP: Depende de abstrações (IUnitOfWork).
/// </summary>
public class ProdutoService : IProdutoService
{
    private readonly IUnitOfWork _unitOfWork;

    public ProdutoService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<ProdutoDto>> ObterPorIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var produto = await _unitOfWork.Produtos.ObterPorIdAsync(id, cancellationToken);

        if (produto is null)
            return Result<ProdutoDto>.Failure("Produto não encontrado.");

        return ProdutoMapper.ToDto(produto);
    }

    public async Task<Result<ProdutoDto>> ObterPorCodigoAsync(string codigo, CancellationToken cancellationToken = default)
    {
        var produto = await _unitOfWork.Produtos.ObterPorCodigoAsync(codigo, cancellationToken);

        if (produto is null)
            return Result<ProdutoDto>.Failure("Produto não encontrado.");

        return ProdutoMapper.ToDto(produto);
    }

    public async Task<Result<IEnumerable<ProdutoDto>>> ObterTodosAsync(CancellationToken cancellationToken = default)
    {
        var produtos = await _unitOfWork.Produtos.ObterTodosAsync(cancellationToken);
        return Result<IEnumerable<ProdutoDto>>.Success(ProdutoMapper.ToDto(produtos));
    }

    public async Task<Result<IEnumerable<ProdutoDto>>> ObterAtivosAsync(CancellationToken cancellationToken = default)
    {
        var produtos = await _unitOfWork.Produtos.ObterAtivosAsync(cancellationToken);
        return Result<IEnumerable<ProdutoDto>>.Success(ProdutoMapper.ToDto(produtos));
    }

    public async Task<Result<IEnumerable<ProdutoDto>>> ObterPorCategoriaAsync(string categoria, CancellationToken cancellationToken = default)
    {
        var produtos = await _unitOfWork.Produtos.ObterPorCategoriaAsync(categoria, cancellationToken);
        return Result<IEnumerable<ProdutoDto>>.Success(ProdutoMapper.ToDto(produtos));
    }

    public async Task<Result<ProdutoDto>> CriarAsync(CriarProdutoDto dto, CancellationToken cancellationToken = default)
    {
        var existente = await _unitOfWork.Produtos.ObterPorCodigoAsync(dto.Codigo, cancellationToken);

        if (existente is not null)
            return Result<ProdutoDto>.Failure("Já existe um produto com este código.");

        try
        {
            var parametros = ProdutoMapper.ToParametros(dto);
            var produto = Produto.Criar(parametros);

            await _unitOfWork.Produtos.AdicionarAsync(produto, cancellationToken);
            await _unitOfWork.CommitAsync(cancellationToken);

            return ProdutoMapper.ToDto(produto);
        }
        catch (ArgumentException ex)
        {
            return Result<ProdutoDto>.Failure(ex.Message);
        }
    }

    public async Task<Result<ProdutoDto>> AtualizarAsync(Guid id, AtualizarProdutoDto dto, CancellationToken cancellationToken = default)
    {
        var produto = await _unitOfWork.Produtos.ObterPorIdAsync(id, cancellationToken);

        if (produto is null)
            return Result<ProdutoDto>.Failure("Produto não encontrado.");

        try
        {
            var parametros = ProdutoMapper.ToParametros(dto);
            produto.Atualizar(parametros);

            await _unitOfWork.Produtos.AtualizarAsync(produto, cancellationToken);
            await _unitOfWork.CommitAsync(cancellationToken);

            return ProdutoMapper.ToDto(produto);
        }
        catch (ArgumentException ex)
        {
            return Result<ProdutoDto>.Failure(ex.Message);
        }
    }

    public async Task<Result> DesativarAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var produto = await _unitOfWork.Produtos.ObterPorIdAsync(id, cancellationToken);

        if (produto is null)
            return Result.Failure("Produto não encontrado.");

        produto.Desativar();

        await _unitOfWork.Produtos.AtualizarAsync(produto, cancellationToken);
        await _unitOfWork.CommitAsync(cancellationToken);

        return Result.Success();
    }

    public async Task<Result> AtivarAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var produto = await _unitOfWork.Produtos.ObterPorIdAsync(id, cancellationToken);

        if (produto is null)
            return Result.Failure("Produto não encontrado.");

        produto.Ativar();

        await _unitOfWork.Produtos.AtualizarAsync(produto, cancellationToken);
        await _unitOfWork.CommitAsync(cancellationToken);

        return Result.Success();
    }
}
