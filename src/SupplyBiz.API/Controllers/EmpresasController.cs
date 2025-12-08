using Microsoft.AspNetCore.Mvc;
using SupplyBiz.Application.Common;
using SupplyBiz.Application.DTOs;
using SupplyBiz.Application.Interfaces;
using SupplyBiz.Domain.Enums;

namespace SupplyBiz.API.Controllers;

/// <summary>
/// Controller para gerenciamento de Empresas.
/// 
/// Clean Code aplicado:
/// - Nomes significativos refletindo o domínio.
/// - Funções pequenas com responsabilidade única.
/// - Máximo 2 parâmetros por função.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class EmpresasController : ControllerBase
{
    private readonly IEmpresaService _empresaService;

    public EmpresasController(IEmpresaService empresaService)
    {
        _empresaService = empresaService;
    }

    /// <summary>
    /// Obtém todas as empresas cadastradas.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<EmpresaDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> ObterTodos(CancellationToken cancellationToken)
    {
        var result = await _empresaService.ObterTodosAsync(cancellationToken);
        return Ok(result.Value);
    }

    /// <summary>
    /// Obtém uma empresa por ID.
    /// </summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(EmpresaDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ObterPorId(Guid id, CancellationToken cancellationToken)
    {
        var result = await _empresaService.ObterPorIdAsync(id, cancellationToken);
        return FromResult(result);
    }

    /// <summary>
    /// Obtém uma empresa por CNPJ.
    /// </summary>
    [HttpGet("cnpj/{cnpj}")]
    [ProducesResponseType(typeof(EmpresaDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ObterPorCnpj(string cnpj, CancellationToken cancellationToken)
    {
        var result = await _empresaService.ObterPorCnpjAsync(cnpj, cancellationToken);
        return FromResult(result);
    }

    /// <summary>
    /// Obtém fornecedores ativos.
    /// </summary>
    [HttpGet("fornecedores")]
    [ProducesResponseType(typeof(IEnumerable<EmpresaDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> ObterFornecedores(CancellationToken cancellationToken)
    {
        var result = await _empresaService.ObterFornecedoresAtivosAsync(cancellationToken);
        return Ok(result.Value);
    }

    /// <summary>
    /// Obtém compradores ativos.
    /// </summary>
    [HttpGet("compradores")]
    [ProducesResponseType(typeof(IEnumerable<EmpresaDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> ObterCompradores(CancellationToken cancellationToken)
    {
        var result = await _empresaService.ObterCompradoresAtivosAsync(cancellationToken);
        return Ok(result.Value);
    }

    /// <summary>
    /// Cria uma nova empresa.
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(EmpresaDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Criar([FromBody] CriarEmpresaDto dto, CancellationToken cancellationToken)
    {
        var result = await _empresaService.CriarAsync(dto, cancellationToken);

        if (result.IsFailure)
            return BadRequest(result.Error);

        return CreatedAtAction(nameof(ObterPorId), new { id = result.Value!.Id }, result.Value);
    }

    /// <summary>
    /// Atualiza uma empresa existente.
    /// </summary>
    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(EmpresaDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Atualizar(Guid id, [FromBody] AtualizarEmpresaDto dto, CancellationToken cancellationToken)
    {
        var result = await _empresaService.AtualizarAsync(id, dto, cancellationToken);
        return FromResult(result);
    }

    /// <summary>
    /// Adiciona um papel à empresa.
    /// </summary>
    [HttpPost("{id:guid}/papeis/{papel}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> AdicionarPapel(Guid id, PapelEmpresa papel, CancellationToken cancellationToken)
    {
        var result = await _empresaService.AdicionarPapelAsync(id, papel, cancellationToken);
        return FromResult(result);
    }

    /// <summary>
    /// Remove um papel da empresa.
    /// </summary>
    [HttpDelete("{id:guid}/papeis/{papel}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> RemoverPapel(Guid id, PapelEmpresa papel, CancellationToken cancellationToken)
    {
        var result = await _empresaService.RemoverPapelAsync(id, papel, cancellationToken);
        return FromResult(result);
    }

    /// <summary>
    /// Define o endereço da empresa.
    /// </summary>
    [HttpPut("{id:guid}/endereco")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> DefinirEndereco(Guid id, [FromBody] EnderecoDto dto, CancellationToken cancellationToken)
    {
        var result = await _empresaService.DefinirEnderecoAsync(id, dto, cancellationToken);
        return FromResult(result);
    }

    /// <summary>
    /// Homologa um fornecedor para a empresa compradora.
    /// </summary>
    [HttpPost("{id:guid}/fornecedores-homologados/{fornecedorId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> HomologarFornecedor(Guid id, Guid fornecedorId, CancellationToken cancellationToken)
    {
        var result = await _empresaService.HomologarFornecedorAsync(id, fornecedorId, cancellationToken);
        return FromResult(result);
    }

    /// <summary>
    /// Desativa uma empresa.
    /// </summary>
    [HttpPost("{id:guid}/desativar")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Desativar(Guid id, CancellationToken cancellationToken)
    {
        var result = await _empresaService.DesativarAsync(id, cancellationToken);
        return FromResult(result);
    }

    /// <summary>
    /// Ativa uma empresa.
    /// </summary>
    [HttpPost("{id:guid}/ativar")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Ativar(Guid id, CancellationToken cancellationToken)
    {
        var result = await _empresaService.AtivarAsync(id, cancellationToken);
        return FromResult(result);
    }

    private IActionResult FromResult<T>(Result<T> result)
    {
        if (result.IsSuccess)
            return Ok(result.Value);

        return result.Error!.Contains("não encontrad")
            ? NotFound(result.Error)
            : BadRequest(result.Error);
    }

    private IActionResult FromResult(Result result)
    {
        if (result.IsSuccess)
            return NoContent();

        return result.Error!.Contains("não encontrad")
            ? NotFound(result.Error)
            : BadRequest(result.Error);
    }
}
