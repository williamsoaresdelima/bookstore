using Bookstore.Application.Livros;
using Bookstore.Application.Livros.Commands;
using Bookstore.Application.Livros.Queries;
using Bookstore.Application.Common.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Bookstore.Web.Controllers;

/// <summary>
/// Endpoints de gerenciamento de livros.
/// </summary>
[ApiController]
[Route("api/livros")]
public sealed class LivrosController(ISender sender) : ControllerBase
{
    /// <summary>
    /// Lista livros com paginação.
    /// </summary>
    /// <param name="page">Número da página (inicia em 1).</param>
    /// <param name="pageSize">Quantidade de itens por página.</param>
    /// <param name="ct">Token de cancelamento.</param>
    /// <returns>Lista paginada de livros.</returns>
    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<LivroListItemDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<PagedResult<LivroListItemDto>>> List([FromQuery] int page = 1, [FromQuery] int pageSize = 20, CancellationToken ct = default)
    {
        var result = await sender.Send(new GetAllLivrosQuery(page, pageSize), ct);
        return Ok(result);
    }

    /// <summary>
    /// Obtém um livro pelo identificador (CodL).
    /// </summary>
    /// <param name="codL">Código do livro (CodL).</param>
    /// <param name="ct">Token de cancelamento.</param>
    /// <returns>Detalhes do livro.</returns>
    [HttpGet("{codL:int}")]
    [ProducesResponseType(typeof(LivroDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<LivroDto>> Get([FromRoute] int codL, CancellationToken ct = default)
    {
        var dto = await sender.Send(new GetLivroByIdQuery(codL), ct);
        return Ok(dto);
    }

    /// <summary>
    /// Cria um novo livro.
    /// </summary>
    /// <remarks>
    /// O cadastro pode incluir autores (N:N), assuntos (N:N) e preços por canal de compra.
    /// </remarks>
    /// <param name="body">Dados do livro a ser criado.</param>
    /// <param name="ct">Token de cancelamento.</param>
    /// <returns>Livro criado.</returns>
    [HttpPost]
    [ProducesResponseType(typeof(LivroDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<LivroDto>> Create([FromBody] CreateLivroDto body, CancellationToken ct = default)
    {
        var dto = await sender.Send(new CreateLivroCommand(body), ct);
        return CreatedAtAction(nameof(Get), new { codL = dto.CodL }, dto);
    }

    /// <summary>
    /// Atualiza um livro existente.
    /// </summary>
    /// <remarks>
    /// Atualiza também vínculos com autores/assuntos e preços por canal, quando informados.
    /// </remarks>
    /// <param name="codL">Código do livro (CodL).</param>
    /// <param name="body">Dados do livro.</param>
    /// <param name="ct">Token de cancelamento.</param>
    /// <returns>Livro atualizado.</returns>
    [HttpPut("{codL:int}")]
    [ProducesResponseType(typeof(LivroDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<LivroDto>> Update([FromRoute] int codL, [FromBody] UpdateLivroDto body, CancellationToken ct = default)
    {
        var dto = await sender.Send(new UpdateLivroCommand(codL, body), ct);
        return Ok(dto);
    }

    /// <summary>
    /// Remove um livro.
    /// </summary>
    /// <param name="codL">Código do livro (CodL).</param>
    /// <param name="ct">Token de cancelamento.</param>
    /// <returns>Sem conteúdo.</returns>
    [HttpDelete("{codL:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Delete([FromRoute] int codL, CancellationToken ct = default)
    {
        await sender.Send(new DeleteLivroCommand(codL), ct);
        return NoContent();
    }
}
