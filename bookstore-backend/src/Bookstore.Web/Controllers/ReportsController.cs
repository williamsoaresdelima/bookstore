using Bookstore.Application.Reports;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Bookstore.Web.Controllers;

/// <summary>
/// Endpoints de relatórios.
/// </summary>
[ApiController]
[Route("api/reports")]
public sealed class ReportsController(ISender sender) : ControllerBase
{
    /// <summary>
    /// Relatório de livros agrupado por autor.
    /// </summary>
    /// <remarks>
    /// Consulta dados a partir da VIEW VW_BOOKREPORTBYAUTHOR no banco e retorna a estrutura agrupada por autor.
    /// </remarks>
    /// <param name="autorId">(Opcional) Filtra por autor.</param>
    /// <param name="ct">Token de cancelamento.</param>
    /// <returns>Lista de autores com seus livros e assuntos.</returns>
    [HttpGet("books-by-author")]
    [ProducesResponseType(typeof(IReadOnlyList<BookReportAuthorDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<IReadOnlyList<BookReportAuthorDto>>> GetBooksByAuthor([FromQuery] int? autorId, CancellationToken ct = default)
    {
        var result = await sender.Send(new GetBooksByAuthorReportQuery(autorId), ct);
        return Ok(result);
    }
}
