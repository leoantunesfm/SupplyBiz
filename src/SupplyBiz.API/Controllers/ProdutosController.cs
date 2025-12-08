using Microsoft.AspNetCore.Mvc;
using SupplyBiz.Application.Common;
using SupplyBiz.Application.DTOs;
using SupplyBiz.Application.Interfaces;

namespace SupplyBiz.API.Controllers;

/// <summary>
/// Controller para gerenciamento de Produtos.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class ProdutosController : ControllerBase
{
    private readonly IProdutoService _produtoService;

    public ProdutosController(IProdutoService produtoService)
    {
        _produtoService = produtoService;
    }

    /// <summary>
    /// Obtém todos os produtos cadastrados.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<ProdutoDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> ObterTodos(CancellationToken cancellationToken)
    {
        var result = await _produtoService.ObterTodosAsync(cancellationToken);
        return Ok(result.Value);
    }

    /// <summary>
    /// Obtém produtos ativos.
    /// </summary>
    [HttpGet("ativos")]
    [ProducesResponseType(typeof(IEnumerable<ProdutoDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> ObterAtivos(CancellationToken cancellationToken)
    {
        var result = await _produtoService.ObterAtivosAsync(cancellationToken);
        return Ok(result.Value);
    }

    /// <summary>
    /// Obtém um produto por ID.
    /// </summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ProdutoDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ObterPorId(Guid id, CancellationToken cancellationToken)
    {
        var result = await _produtoService.ObterPorIdAsync(id, cancellationToken);
        return FromResult(result);
    }

    /// <summary>
    /// Obtém um produto por código.
    /// </summary>
    [HttpGet("codigo/{codigo}")]
    [ProducesResponseType(typeof(ProdutoDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ObterPorCodigo(string codigo, CancellationToken cancellationToken)
    {
        var result = await _produtoService.ObterPorCodigoAsync(codigo, cancellationToken);
        return FromResult(result);
    }

    /// <summary>
    /// Obtém produtos por categoria.
    /// </summary>
    [HttpGet("categoria/{categoria}")]
    [ProducesResponseType(typeof(IEnumerable<ProdutoDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> ObterPorCategoria(string categoria, CancellationToken cancellationToken)
    {
        var result = await _produtoService.ObterPorCategoriaAsync(categoria, cancellationToken);
        return Ok(result.Value);
    }

    /// <summary>
    /// Cria um novo produto.
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(ProdutoDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Criar([FromBody] CriarProdutoDto dto, CancellationToken cancellationToken)
    {
        var result = await _produtoService.CriarAsync(dto, cancellationToken);

        if (result.IsFailure)
            return BadRequest(result.Error);

        return CreatedAtAction(nameof(ObterPorId), new { id = result.Value!.Id }, result.Value);
    }

    /// <summary>
    /// Atualiza um produto existente.
    /// </summary>
    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(ProdutoDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Atualizar(Guid id, [FromBody] AtualizarProdutoDto dto, CancellationToken cancellationToken)
    {
        var result = await _produtoService.AtualizarAsync(id, dto, cancellationToken);
        return FromResult(result);
    }

    /// <summary>
    /// Desativa um produto.
    /// </summary>
    [HttpPost("{id:guid}/desativar")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Desativar(Guid id, CancellationToken cancellationToken)
    {
        var result = await _produtoService.DesativarAsync(id, cancellationToken);
        return FromResult(result);
    }

    /// <summary>
    /// Ativa um produto.
    /// </summary>
    [HttpPost("{id:guid}/ativar")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Ativar(Guid id, CancellationToken cancellationToken)
    {
        var result = await _produtoService.AtivarAsync(id, cancellationToken);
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
