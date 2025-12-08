using SupplyBiz.Application.Common;
using SupplyBiz.Application.DTOs;
using SupplyBiz.Application.Interfaces;
using SupplyBiz.Application.Mappers;
using SupplyBiz.Domain.Entities;
using SupplyBiz.Domain.Enums;
using SupplyBiz.Domain.Interfaces;
using SupplyBiz.Domain.ValueObjects;

namespace SupplyBiz.Application.Services;

/// <summary>
/// Implementação do serviço de Empresa.
/// 
/// Princípios SOLID aplicados:
/// - SRP: Responsabilidade única de orquestrar operações de Empresa.
/// - DIP: Depende de abstrações (IUnitOfWork, IEmpresaRepository).
/// 
/// Clean Code aplicado:
/// - Funções pequenas com responsabilidade única.
/// - Máximo 2 parâmetros por função (usando DTOs para agrupar).
/// - Nomes significativos no domínio.
/// </summary>
public class EmpresaService : IEmpresaService
{
    private readonly IUnitOfWork _unitOfWork;

    public EmpresaService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<EmpresaDto>> ObterPorIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var empresa = await _unitOfWork.Empresas.ObterPorIdAsync(id, cancellationToken);

        if (empresa is null)
            return Result<EmpresaDto>.Failure("Empresa não encontrada.");

        return EmpresaMapper.ToDto(empresa);
    }

    public async Task<Result<EmpresaDto>> ObterPorCnpjAsync(string cnpj, CancellationToken cancellationToken = default)
    {
        var empresa = await _unitOfWork.Empresas.ObterPorCnpjAsync(cnpj, cancellationToken);

        if (empresa is null)
            return Result<EmpresaDto>.Failure("Empresa não encontrada.");

        return EmpresaMapper.ToDto(empresa);
    }

    public async Task<Result<IEnumerable<EmpresaDto>>> ObterTodosAsync(CancellationToken cancellationToken = default)
    {
        var empresas = await _unitOfWork.Empresas.ObterTodosAsync(cancellationToken);
        return Result<IEnumerable<EmpresaDto>>.Success(EmpresaMapper.ToDto(empresas));
    }

    public async Task<Result<IEnumerable<EmpresaDto>>> ObterFornecedoresAtivosAsync(CancellationToken cancellationToken = default)
    {
        var empresas = await _unitOfWork.Empresas.ObterFornecedoresAtivosAsync(cancellationToken);
        return Result<IEnumerable<EmpresaDto>>.Success(EmpresaMapper.ToDto(empresas));
    }

    public async Task<Result<IEnumerable<EmpresaDto>>> ObterCompradoresAtivosAsync(CancellationToken cancellationToken = default)
    {
        var empresas = await _unitOfWork.Empresas.ObterCompradoresAtivosAsync(cancellationToken);
        return Result<IEnumerable<EmpresaDto>>.Success(EmpresaMapper.ToDto(empresas));
    }

    public async Task<Result<EmpresaDto>> CriarAsync(CriarEmpresaDto dto, CancellationToken cancellationToken = default)
    {
        var existente = await _unitOfWork.Empresas.ObterPorCnpjAsync(dto.Cnpj, cancellationToken);

        if (existente is not null)
            return Result<EmpresaDto>.Failure("Já existe uma empresa com este CNPJ.");

        try
        {
            var parametros = EmpresaMapper.ToParametros(dto);
            var empresa = Empresa.Criar(parametros);

            await _unitOfWork.Empresas.AdicionarAsync(empresa, cancellationToken);
            await _unitOfWork.CommitAsync(cancellationToken);

            return EmpresaMapper.ToDto(empresa);
        }
        catch (ArgumentException ex)
        {
            return Result<EmpresaDto>.Failure(ex.Message);
        }
    }

    public async Task<Result<EmpresaDto>> AtualizarAsync(Guid id, AtualizarEmpresaDto dto, CancellationToken cancellationToken = default)
    {
        var empresa = await _unitOfWork.Empresas.ObterPorIdAsync(id, cancellationToken);

        if (empresa is null)
            return Result<EmpresaDto>.Failure("Empresa não encontrada.");

        await _unitOfWork.Empresas.AtualizarAsync(empresa, cancellationToken);
        await _unitOfWork.CommitAsync(cancellationToken);

        return EmpresaMapper.ToDto(empresa);
    }

    public async Task<Result> AdicionarPapelAsync(Guid id, PapelEmpresa papel, CancellationToken cancellationToken = default)
    {
        var empresa = await _unitOfWork.Empresas.ObterPorIdAsync(id, cancellationToken);

        if (empresa is null)
            return Result.Failure("Empresa não encontrada.");

        empresa.AdicionarPapel(papel);

        await _unitOfWork.Empresas.AtualizarAsync(empresa, cancellationToken);
        await _unitOfWork.CommitAsync(cancellationToken);

        return Result.Success();
    }

    public async Task<Result> RemoverPapelAsync(Guid id, PapelEmpresa papel, CancellationToken cancellationToken = default)
    {
        var empresa = await _unitOfWork.Empresas.ObterPorIdAsync(id, cancellationToken);

        if (empresa is null)
            return Result.Failure("Empresa não encontrada.");

        empresa.RemoverPapel(papel);

        await _unitOfWork.Empresas.AtualizarAsync(empresa, cancellationToken);
        await _unitOfWork.CommitAsync(cancellationToken);

        return Result.Success();
    }

    public async Task<Result> DefinirEnderecoAsync(Guid id, EnderecoDto dto, CancellationToken cancellationToken = default)
    {
        var empresa = await _unitOfWork.Empresas.ObterPorIdAsync(id, cancellationToken);

        if (empresa is null)
            return Result.Failure("Empresa não encontrada.");

        try
        {
            var parametros = new EnderecoParametros(
                dto.Logradouro,
                dto.Numero,
                dto.Complemento,
                dto.Bairro,
                dto.Cidade,
                dto.Estado,
                dto.Cep);

            var endereco = Endereco.Criar(parametros);
            empresa.DefinirEndereco(endereco);

            await _unitOfWork.Empresas.AtualizarAsync(empresa, cancellationToken);
            await _unitOfWork.CommitAsync(cancellationToken);

            return Result.Success();
        }
        catch (ArgumentException ex)
        {
            return Result.Failure(ex.Message);
        }
    }

    public async Task<Result> HomologarFornecedorAsync(Guid compradoraId, Guid fornecedorId, CancellationToken cancellationToken = default)
    {
        var compradora = await _unitOfWork.Empresas.ObterPorIdAsync(compradoraId, cancellationToken);

        if (compradora is null)
            return Result.Failure("Empresa compradora não encontrada.");

        var fornecedor = await _unitOfWork.Empresas.ObterPorIdAsync(fornecedorId, cancellationToken);

        if (fornecedor is null)
            return Result.Failure("Empresa fornecedora não encontrada.");

        try
        {
            compradora.HomologarFornecedor(fornecedor);

            await _unitOfWork.Empresas.AtualizarAsync(compradora, cancellationToken);
            await _unitOfWork.CommitAsync(cancellationToken);

            return Result.Success();
        }
        catch (InvalidOperationException ex)
        {
            return Result.Failure(ex.Message);
        }
    }

    public async Task<Result> DesativarAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var empresa = await _unitOfWork.Empresas.ObterPorIdAsync(id, cancellationToken);

        if (empresa is null)
            return Result.Failure("Empresa não encontrada.");

        empresa.Desativar();

        await _unitOfWork.Empresas.AtualizarAsync(empresa, cancellationToken);
        await _unitOfWork.CommitAsync(cancellationToken);

        return Result.Success();
    }

    public async Task<Result> AtivarAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var empresa = await _unitOfWork.Empresas.ObterPorIdAsync(id, cancellationToken);

        if (empresa is null)
            return Result.Failure("Empresa não encontrada.");

        empresa.Ativar();

        await _unitOfWork.Empresas.AtualizarAsync(empresa, cancellationToken);
        await _unitOfWork.CommitAsync(cancellationToken);

        return Result.Success();
    }
}
