using Bookstore.Application.Abstractions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Bookstore.Application.Reports;

public sealed record GetBooksByAuthorReportQuery(int? AutorId = null) : IRequest<IReadOnlyList<BookReportAuthorDto>>;

public sealed class GetBooksByAuthorReportQueryHandler(IBookstoreDbContext db)
    : IRequestHandler<GetBooksByAuthorReportQuery, IReadOnlyList<BookReportAuthorDto>>
{
    public async Task<IReadOnlyList<BookReportAuthorDto>> Handle(GetBooksByAuthorReportQuery request, CancellationToken cancellationToken)
    {
        var query = db.BookReportByAuthor.AsNoTracking();

        if (request.AutorId is not null)
        {
            query = query.Where(x => x.AutorId == request.AutorId.Value);
        }

        var rows = await query.ToListAsync(cancellationToken);

        var authors = rows
            .GroupBy(r => new { r.AutorId, r.AutorNome })
            .Select(authorGroup =>
            {
                var books = authorGroup
                    .GroupBy(r => new
                    {
                        r.LivroId,
                        r.LivroTitulo,
                        r.LivroEditora,
                        r.LivroEdicao,
                        r.LivroAnoPublicacao
                    })
                    .Select(bookGroup =>
                    {
                        var subjects = bookGroup
                            .Where(r => r.AssuntoId is not null)
                            .GroupBy(r => new { AssuntoId = r.AssuntoId!.Value, AssuntoDescricao = r.AssuntoDescricao! })
                            .Select(g => new BookReportSubjectDto(g.Key.AssuntoId, g.Key.AssuntoDescricao))
                            .OrderBy(s => s.AssuntoDescricao)
                            .ToList();

                        return new BookReportBookDto(
                            bookGroup.Key.LivroId,
                            bookGroup.Key.LivroTitulo,
                            bookGroup.Key.LivroEditora,
                            bookGroup.Key.LivroEdicao,
                            bookGroup.Key.LivroAnoPublicacao,
                            subjects);
                    })
                    .OrderBy(b => b.LivroTitulo)
                    .ToList();

                return new BookReportAuthorDto(authorGroup.Key.AutorId, authorGroup.Key.AutorNome, books);
            })
            .OrderBy(a => a.AutorNome)
            .ToList();

        return authors;
    }
}
