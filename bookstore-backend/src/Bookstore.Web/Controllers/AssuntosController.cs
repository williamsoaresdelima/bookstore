using Bookstore.Application.Assuntos;
using Bookstore.Application.Assuntos.Commands;
using Bookstore.Application.Assuntos.Queries;
using Bookstore.Application.Common.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Bookstore.Web.Controllers;

/// <summary>
/// Endpoints de gerenciamento de assuntos.
/// </summary>
[ApiController]
[Route("api/assuntos")]
public sealed class AssuntosController(ISender sender) : ControllerBase
{
    /// <summary>
    /// Lista assuntos com paginação.
    /// </summary>
    /// <param name="page">Número da página (inicia em 1).</param>
    /// <param name="pageSize">Quantidade de itens por página.</param>
    /// <param name="ct">Token de cancelamento.</param>
    /// <returns>Lista paginada de assuntos.</returns>
    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<AssuntoDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<PagedResult<AssuntoDto>>> List([FromQuery] int page = 1, [FromQuery] int pageSize = 20, CancellationToken ct = default)
    {
        var result = await sender.Send(new GetAllAssuntosQuery(page, pageSize), ct);
        return Ok(result);
    }

    /// <summary>
    /// Obtém um assunto pelo identificador (codAs).
    /// </summary>
    /// <param name="codAs">Código do assunto (codAs).</param>
    /// <param name="ct">Token de cancelamento.</param>
    /// <returns>Dados do assunto.</returns>
    [HttpGet("{codAs:int}")]
    [ProducesResponseType(typeof(AssuntoDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<AssuntoDto>> Get([FromRoute] int codAs, CancellationToken ct = default)
    {
        var dto = await sender.Send(new GetAssuntoByIdQuery(codAs), ct);
        return Ok(dto);
    }

    /// <summary>
    /// Cria um novo assunto.
    /// </summary>
    /// <param name="body">Dados do assunto.</param>
    /// <param name="ct">Token de cancelamento.</param>
    /// <returns>Assunto criado.</returns>
    [HttpPost]
    [ProducesResponseType(typeof(AssuntoDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<AssuntoDto>> Create([FromBody] CreateAssuntoDto body, CancellationToken ct = default)
    {
        var dto = await sender.Send(new CreateAssuntoCommand(body), ct);
        return CreatedAtAction(nameof(Get), new { codAs = dto.CodAs }, dto);
    }

    /// <summary>
    /// Atualiza um assunto existente.
    /// </summary>
    /// <param name="codAs">Código do assunto (codAs).</param>
    /// <param name="body">Dados do assunto.</param>
    /// <param name="ct">Token de cancelamento.</param>
    /// <returns>Assunto atualizado.</returns>
    [HttpPut("{codAs:int}")]
    [ProducesResponseType(typeof(AssuntoDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<AssuntoDto>> Update([FromRoute] int codAs, [FromBody] UpdateAssuntoDto body, CancellationToken ct = default)
    {
        var dto = await sender.Send(new UpdateAssuntoCommand(codAs, body), ct);
        return Ok(dto);
    }

    /// <summary>
    /// Remove um assunto.
    /// </summary>
    /// <param name="codAs">Código do assunto (codAs).</param>
    /// <param name="ct">Token de cancelamento.</param>
    /// <returns>Sem conteúdo.</returns>
    [HttpDelete("{codAs:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Delete([FromRoute] int codAs, CancellationToken ct = default)
    {
        await sender.Send(new DeleteAssuntoCommand(codAs), ct);
        return NoContent();
    }
}
