using Bookstore.Application.Abstractions.Repositories;
using Bookstore.Application.Common.Models;
using MediatR;

namespace Bookstore.Application.Livros.Queries;

public sealed record GetAllLivrosQuery(int Page = 1, int PageSize = 20) : IRequest<PagedResult<LivroListItemDto>>;

public sealed class GetAllLivrosQueryHandler(ILivroRepository livros)
    : IRequestHandler<GetAllLivrosQuery, PagedResult<LivroListItemDto>>
{
    public Task<PagedResult<LivroListItemDto>> Handle(GetAllLivrosQuery request, CancellationToken cancellationToken)
    {
        return livros.GetAllAsync(request.Page, request.PageSize, cancellationToken);
    }
}
