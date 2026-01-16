using Bookstore.Application.Autores;
using Bookstore.Application.Autores.Commands;
using Bookstore.Application.Autores.Queries;
using Bookstore.Application.Common.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Bookstore.Web.Controllers;

/// <summary>
/// Endpoints de gerenciamento de autores.
/// </summary>
[ApiController]
[Route("api/autores")]
public sealed class AutoresController(ISender sender) : ControllerBase
{
    /// <summary>
    /// Lista autores com paginação.
    /// </summary>
    /// <param name="page">Número da página (inicia em 1).</param>
    /// <param name="pageSize">Quantidade de itens por página.</param>
    /// <param name="ct">Token de cancelamento.</param>
    /// <returns>Lista paginada de autores.</returns>
    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<AutorDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<PagedResult<AutorDto>>> List([FromQuery] int page = 1, [FromQuery] int pageSize = 20, CancellationToken ct = default)
    {
        var result = await sender.Send(new GetAllAutoresQuery(page, pageSize), ct);
        return Ok(result);
    }

    /// <summary>
    /// Obtém um autor pelo identificador (CodAu).
    /// </summary>
    /// <param name="codAu">Código do autor (CodAu).</param>
    /// <param name="ct">Token de cancelamento.</param>
    /// <returns>Dados do autor.</returns>
    [HttpGet("{codAu:int}")]
    [ProducesResponseType(typeof(AutorDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<AutorDto>> Get([FromRoute] int codAu, CancellationToken ct = default)
    {
        var dto = await sender.Send(new GetAutorByIdQuery(codAu), ct);
        return Ok(dto);
    }

    /// <summary>
    /// Cria um novo autor.
    /// </summary>
    /// <param name="body">Dados do autor.</param>
    /// <param name="ct">Token de cancelamento.</param>
    /// <returns>Autor criado.</returns>
    [HttpPost]
    [ProducesResponseType(typeof(AutorDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<AutorDto>> Create([FromBody] CreateAutorDto body, CancellationToken ct = default)
    {
        var dto = await sender.Send(new CreateAutorCommand(body), ct);
        return CreatedAtAction(nameof(Get), new { codAu = dto.CodAu }, dto);
    }

    /// <summary>
    /// Atualiza um autor existente.
    /// </summary>
    /// <param name="codAu">Código do autor (CodAu).</param>
    /// <param name="body">Dados do autor.</param>
    /// <param name="ct">Token de cancelamento.</param>
    /// <returns>Autor atualizado.</returns>
    [HttpPut("{codAu:int}")]
    [ProducesResponseType(typeof(AutorDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<AutorDto>> Update([FromRoute] int codAu, [FromBody] UpdateAutorDto body, CancellationToken ct = default)
    {
        var dto = await sender.Send(new UpdateAutorCommand(codAu, body), ct);
        return Ok(dto);
    }

    /// <summary>
    /// Remove um autor.
    /// </summary>
    /// <param name="codAu">Código do autor (CodAu).</param>
    /// <param name="ct">Token de cancelamento.</param>
    /// <returns>Sem conteúdo.</returns>
    [HttpDelete("{codAu:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Delete([FromRoute] int codAu, CancellationToken ct = default)
    {
        await sender.Send(new DeleteAutorCommand(codAu), ct);
        return NoContent();
    }
}
