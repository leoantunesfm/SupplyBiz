using Microsoft.AspNetCore.Mvc;
using SupplyBiz.Application.Common;
using SupplyBiz.Application.DTOs;
using SupplyBiz.Application.Interfaces;
using SupplyBiz.Domain.Enums;

namespace SupplyBiz.API.Controllers;

/// <summary>
/// Controller para gerenciamento de Cotações.
/// 
/// Princípio SOLID aplicado: SRP (Single Responsibility)
/// - Responsabilidade única de expor endpoints relacionados a Cotações.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class CotacoesController : ControllerBase
{
    private readonly ICotacaoService _cotacaoService;

    public CotacoesController(ICotacaoService cotacaoService)
    {
        _cotacaoService = cotacaoService;
    }

    /// <summary>
    /// Obtém uma cotação por ID.
    /// </summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(CotacaoDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ObterPorId(Guid id, CancellationToken cancellationToken)
    {
        var result = await _cotacaoService.ObterPorIdAsync(id, cancellationToken);
        return FromResult(result);
    }

    /// <summary>
    /// Obtém uma cotação por código.
    /// </summary>
    [HttpGet("codigo/{codigo}")]
    [ProducesResponseType(typeof(CotacaoDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ObterPorCodigo(string codigo, CancellationToken cancellationToken)
    {
        var result = await _cotacaoService.ObterPorCodigoAsync(codigo, cancellationToken);
        return FromResult(result);
    }

    /// <summary>
    /// Obtém cotações de uma empresa compradora.
    /// </summary>
    [HttpGet("empresa/{empresaId:guid}")]
    [ProducesResponseType(typeof(IEnumerable<CotacaoResumoDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> ObterPorEmpresa(Guid empresaId, CancellationToken cancellationToken)
    {
        var result = await _cotacaoService.ObterPorEmpresaAsync(empresaId, cancellationToken);
        return Ok(result.Value);
    }

    /// <summary>
    /// Obtém cotações por status.
    /// </summary>
    [HttpGet("status/{status}")]
    [ProducesResponseType(typeof(IEnumerable<CotacaoResumoDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> ObterPorStatus(StatusCotacao status, CancellationToken cancellationToken)
    {
        var result = await _cotacaoService.ObterPorStatusAsync(status, cancellationToken);
        return Ok(result.Value);
    }

    /// <summary>
    /// Obtém cotações públicas abertas.
    /// </summary>
    [HttpGet("publicas")]
    [ProducesResponseType(typeof(IEnumerable<CotacaoResumoDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> ObterPublicasAbertas(CancellationToken cancellationToken)
    {
        var result = await _cotacaoService.ObterPublicasAbertasAsync(cancellationToken);
        return Ok(result.Value);
    }

    /// <summary>
    /// Obtém cotações disponíveis para um fornecedor.
    /// </summary>
    [HttpGet("fornecedor/{fornecedorId:guid}/disponiveis")]
    [ProducesResponseType(typeof(IEnumerable<CotacaoResumoDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ObterDisponiveisParaFornecedor(Guid fornecedorId, CancellationToken cancellationToken)
    {
        var result = await _cotacaoService.ObterDisponiveisParaFornecedorAsync(fornecedorId, cancellationToken);
        return FromResultList(result);
    }

    /// <summary>
    /// Cria uma nova cotação.
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(CotacaoDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Criar([FromBody] CriarCotacaoDto dto, CancellationToken cancellationToken)
    {
        var result = await _cotacaoService.CriarAsync(dto, cancellationToken);

        if (result.IsFailure)
            return BadRequest(result.Error);

        return CreatedAtAction(nameof(ObterPorId), new { id = result.Value!.Id }, result.Value);
    }

    /// <summary>
    /// Adiciona um item à cotação.
    /// </summary>
    [HttpPost("{id:guid}/itens")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> AdicionarItem(Guid id, [FromBody] AdicionarItemCotacaoDto dto, CancellationToken cancellationToken)
    {
        var result = await _cotacaoService.AdicionarItemAsync(id, dto, cancellationToken);
        return FromResult(result);
    }

    /// <summary>
    /// Remove um item da cotação.
    /// </summary>
    [HttpDelete("{id:guid}/itens/{itemId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> RemoverItem(Guid id, Guid itemId, CancellationToken cancellationToken)
    {
        var result = await _cotacaoService.RemoverItemAsync(id, itemId, cancellationToken);
        return FromResult(result);
    }

    /// <summary>
    /// Convida um fornecedor para cotação privada.
    /// </summary>
    [HttpPost("{id:guid}/fornecedores")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> ConvidarFornecedor(Guid id, [FromBody] ConvidarFornecedorDto dto, CancellationToken cancellationToken)
    {
        var result = await _cotacaoService.ConvidarFornecedorAsync(id, dto, cancellationToken);
        return FromResult(result);
    }

    /// <summary>
    /// Remove um fornecedor convidado da cotação.
    /// </summary>
    [HttpDelete("{id:guid}/fornecedores/{fornecedorId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> RemoverFornecedorConvidado(Guid id, Guid fornecedorId, CancellationToken cancellationToken)
    {
        var result = await _cotacaoService.RemoverFornecedorConvidadoAsync(id, fornecedorId, cancellationToken);
        return FromResult(result);
    }

    /// <summary>
    /// Publica a cotação.
    /// </summary>
    [HttpPost("{id:guid}/publicar")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Publicar(Guid id, CancellationToken cancellationToken)
    {
        var result = await _cotacaoService.PublicarAsync(id, cancellationToken);
        return FromResult(result);
    }

    /// <summary>
    /// Inicia análise da cotação.
    /// </summary>
    [HttpPost("{id:guid}/iniciar-analise")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> IniciarAnalise(Guid id, CancellationToken cancellationToken)
    {
        var result = await _cotacaoService.IniciarAnaliseAsync(id, cancellationToken);
        return FromResult(result);
    }

    /// <summary>
    /// Finaliza a cotação.
    /// </summary>
    [HttpPost("{id:guid}/finalizar")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Finalizar(Guid id, CancellationToken cancellationToken)
    {
        var result = await _cotacaoService.FinalizarAsync(id, cancellationToken);
        return FromResult(result);
    }

    /// <summary>
    /// Cancela a cotação.
    /// </summary>
    [HttpPost("{id:guid}/cancelar")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Cancelar(Guid id, CancellationToken cancellationToken)
    {
        var result = await _cotacaoService.CancelarAsync(id, cancellationToken);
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

    private IActionResult FromResultList<T>(Result<IEnumerable<T>> result)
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
