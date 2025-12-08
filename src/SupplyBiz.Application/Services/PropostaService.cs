using SupplyBiz.Application.Common;
using SupplyBiz.Application.DTOs;
using SupplyBiz.Application.Interfaces;
using SupplyBiz.Application.Mappers;
using SupplyBiz.Domain.Entities;
using SupplyBiz.Domain.Enums;
using SupplyBiz.Domain.Factories;
using SupplyBiz.Domain.Interfaces;
using SupplyBiz.Domain.ValueObjects;

namespace SupplyBiz.Application.Services;

/// <summary>
/// Implementação do serviço de Proposta.
/// 
/// Princípios SOLID aplicados:
/// - SRP: Responsabilidade única de orquestrar operações de Proposta.
/// - DIP: Depende de abstrações (IUnitOfWork, IPropostaFactory).
/// 
/// Padrões GoF aplicados:
/// - Factory Method: Utiliza IPropostaFactory para criação de propostas com validações.
/// </summary>
public class PropostaService : IPropostaService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IPropostaFactory _propostaFactory;

    public PropostaService(IUnitOfWork unitOfWork, IPropostaFactory propostaFactory)
    {
        _unitOfWork = unitOfWork;
        _propostaFactory = propostaFactory;
    }

    public async Task<Result<PropostaDto>> ObterPorIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var proposta = await _unitOfWork.Propostas.ObterComItensAsync(id, cancellationToken);

        if (proposta is null)
            return Result<PropostaDto>.Failure("Proposta não encontrada.");

        return PropostaMapper.ToDto(proposta);
    }

    public async Task<Result<PropostaDto>> ObterPorCodigoAsync(string codigo, CancellationToken cancellationToken = default)
    {
        var proposta = await _unitOfWork.Propostas.ObterPorCodigoAsync(codigo, cancellationToken);

        if (proposta is null)
            return Result<PropostaDto>.Failure("Proposta não encontrada.");

        return PropostaMapper.ToDto(proposta);
    }

    public async Task<Result<IEnumerable<PropostaResumoDto>>> ObterPorCotacaoAsync(Guid cotacaoId, CancellationToken cancellationToken = default)
    {
        var propostas = await _unitOfWork.Propostas.ObterPorCotacaoAsync(cotacaoId, cancellationToken);
        return Result<IEnumerable<PropostaResumoDto>>.Success(PropostaMapper.ToResumoDto(propostas));
    }

    public async Task<Result<IEnumerable<PropostaResumoDto>>> ObterPorFornecedorAsync(Guid fornecedorId, CancellationToken cancellationToken = default)
    {
        var propostas = await _unitOfWork.Propostas.ObterPorFornecedorAsync(fornecedorId, cancellationToken);
        return Result<IEnumerable<PropostaResumoDto>>.Success(PropostaMapper.ToResumoDto(propostas));
    }

    public async Task<Result<PropostaDto>> CriarAsync(CriarPropostaDto dto, CancellationToken cancellationToken = default)
    {
        var cotacao = await _unitOfWork.Cotacoes.ObterComItensAsync(dto.CotacaoId, cancellationToken);

        if (cotacao is null)
            return Result<PropostaDto>.Failure("Cotação não encontrada.");

        var fornecedor = await _unitOfWork.Empresas.ObterPorIdAsync(dto.EmpresaFornecedoraId, cancellationToken);

        if (fornecedor is null)
            return Result<PropostaDto>.Failure("Empresa fornecedora não encontrada.");

        try
        {
            var parametros = new CriarPropostaParametros(
                cotacao,
                fornecedor,
                dto.ValidadeDias,
                dto.CondicoesComerciais,
                dto.Observacoes);

            var proposta = _propostaFactory.CriarProposta(parametros);

            await _unitOfWork.Propostas.AdicionarAsync(proposta, cancellationToken);
            await _unitOfWork.CommitAsync(cancellationToken);

            return PropostaMapper.ToDto(proposta);
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
        {
            return Result<PropostaDto>.Failure(ex.Message);
        }
    }

    public async Task<Result> AdicionarItemAsync(Guid propostaId, AdicionarItemPropostaDto dto, CancellationToken cancellationToken = default)
    {
        var proposta = await _unitOfWork.Propostas.ObterComItensAsync(propostaId, cancellationToken);

        if (proposta is null)
            return Result.Failure("Proposta não encontrada.");

        var cotacao = await _unitOfWork.Cotacoes.ObterComItensAsync(proposta.CotacaoId, cancellationToken);
        var itemCotacao = cotacao?.Itens.FirstOrDefault(i => i.Id == dto.ItemCotacaoId);

        if (itemCotacao is null)
            return Result.Failure("Item da cotação não encontrado.");

        try
        {
            var parametros = new ItemPropostaParametros(
                proposta.Id,
                itemCotacao,
                Dinheiro.Criar(dto.PrecoUnitario),
                dto.Quantidade,
                dto.PrazoEntregaDias,
                dto.Observacao);

            var item = ItemProposta.Criar(parametros);
            proposta.AdicionarItem(item);

            await _unitOfWork.Propostas.AtualizarAsync(proposta, cancellationToken);
            await _unitOfWork.CommitAsync(cancellationToken);

            return Result.Success();
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
        {
            return Result.Failure(ex.Message);
        }
    }

    public async Task<Result> RemoverItemAsync(Guid propostaId, Guid itemId, CancellationToken cancellationToken = default)
    {
        var proposta = await _unitOfWork.Propostas.ObterComItensAsync(propostaId, cancellationToken);

        if (proposta is null)
            return Result.Failure("Proposta não encontrada.");

        try
        {
            proposta.RemoverItem(itemId);

            await _unitOfWork.Propostas.AtualizarAsync(proposta, cancellationToken);
            await _unitOfWork.CommitAsync(cancellationToken);

            return Result.Success();
        }
        catch (InvalidOperationException ex)
        {
            return Result.Failure(ex.Message);
        }
    }

    public async Task<Result> EnviarAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var proposta = await _unitOfWork.Propostas.ObterComItensAsync(id, cancellationToken);

        if (proposta is null)
            return Result.Failure("Proposta não encontrada.");

        try
        {
            proposta.Enviar();

            await _unitOfWork.Propostas.AtualizarAsync(proposta, cancellationToken);
            await _unitOfWork.CommitAsync(cancellationToken);

            return Result.Success();
        }
        catch (InvalidOperationException ex)
        {
            return Result.Failure(ex.Message);
        }
    }

    public async Task<Result> AceitarAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var proposta = await _unitOfWork.Propostas.ObterPorIdAsync(id, cancellationToken);

        if (proposta is null)
            return Result.Failure("Proposta não encontrada.");

        try
        {
            proposta.Aceitar();

            await _unitOfWork.Propostas.AtualizarAsync(proposta, cancellationToken);
            await _unitOfWork.CommitAsync(cancellationToken);

            return Result.Success();
        }
        catch (InvalidOperationException ex)
        {
            return Result.Failure(ex.Message);
        }
    }

    public async Task<Result> RecusarAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var proposta = await _unitOfWork.Propostas.ObterPorIdAsync(id, cancellationToken);

        if (proposta is null)
            return Result.Failure("Proposta não encontrada.");

        try
        {
            proposta.Recusar();

            await _unitOfWork.Propostas.AtualizarAsync(proposta, cancellationToken);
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
        var proposta = await _unitOfWork.Propostas.ObterPorIdAsync(id, cancellationToken);

        if (proposta is null)
            return Result.Failure("Proposta não encontrada.");

        try
        {
            proposta.Cancelar();

            await _unitOfWork.Propostas.AtualizarAsync(proposta, cancellationToken);
            await _unitOfWork.CommitAsync(cancellationToken);

            return Result.Success();
        }
        catch (InvalidOperationException ex)
        {
            return Result.Failure(ex.Message);
        }
    }
}
