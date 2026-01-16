using Bookstore.Application.CanaisCompra;
using Bookstore.Application.CanaisCompra.Commands;
using Bookstore.Application.CanaisCompra.Queries;
using Bookstore.Application.Common.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Bookstore.Web.Controllers;

/// <summary>
/// Endpoints de gerenciamento de canais de compra.
/// </summary>
[ApiController]
[Route("api/canais-compra")]
public sealed class CanaisCompraController(ISender sender) : ControllerBase
{
    /// <summary>
    /// Lista canais de compra com paginação.
    /// </summary>
    /// <param name="page">Número da página (inicia em 1).</param>
    /// <param name="pageSize">Quantidade de itens por página.</param>
    /// <param name="ct">Token de cancelamento.</param>
    /// <returns>Lista paginada de canais de compra.</returns>
    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<CanalCompraDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<PagedResult<CanalCompraDto>>> List([FromQuery] int page = 1, [FromQuery] int pageSize = 20, CancellationToken ct = default)
    {
        var result = await sender.Send(new GetAllCanaisCompraQuery(page, pageSize), ct);
        return Ok(result);
    }

    /// <summary>
    /// Obtém um canal de compra pelo identificador.
    /// </summary>
    /// <param name="codCanal">Código do canal de compra.</param>
    /// <param name="ct">Token de cancelamento.</param>
    /// <returns>Dados do canal de compra.</returns>
    [HttpGet("{codCanal:int}")]
    [ProducesResponseType(typeof(CanalCompraDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<CanalCompraDto>> Get([FromRoute] int codCanal, CancellationToken ct = default)
    {
        var dto = await sender.Send(new GetCanalCompraByIdQuery(codCanal), ct);
        return Ok(dto);
    }

    /// <summary>
    /// Cria um novo canal de compra.
    /// </summary>
    /// <param name="body">Dados do canal de compra.</param>
    /// <param name="ct">Token de cancelamento.</param>
    /// <returns>Canal de compra criado.</returns>
    [HttpPost]
    [ProducesResponseType(typeof(CanalCompraDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<CanalCompraDto>> Create([FromBody] CreateCanalCompraDto body, CancellationToken ct = default)
    {
        var dto = await sender.Send(new CreateCanalCompraCommand(body), ct);
        return CreatedAtAction(nameof(Get), new { codCanal = dto.CodCanal }, dto);
    }

    /// <summary>
    /// Atualiza um canal de compra existente.
    /// </summary>
    /// <param name="codCanal">Código do canal de compra.</param>
    /// <param name="body">Dados do canal de compra.</param>
    /// <param name="ct">Token de cancelamento.</param>
    /// <returns>Canal de compra atualizado.</returns>
    [HttpPut("{codCanal:int}")]
    [ProducesResponseType(typeof(CanalCompraDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<CanalCompraDto>> Update([FromRoute] int codCanal, [FromBody] UpdateCanalCompraDto body, CancellationToken ct = default)
    {
        var dto = await sender.Send(new UpdateCanalCompraCommand(codCanal, body), ct);
        return Ok(dto);
    }

    /// <summary>
    /// Remove um canal de compra.
    /// </summary>
    /// <param name="codCanal">Código do canal de compra.</param>
    /// <param name="ct">Token de cancelamento.</param>
    /// <returns>Sem conteúdo.</returns>
    [HttpDelete("{codCanal:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Delete([FromRoute] int codCanal, CancellationToken ct = default)
    {
        await sender.Send(new DeleteCanalCompraCommand(codCanal), ct);
        return NoContent();
    }
}
