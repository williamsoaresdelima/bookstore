using Bookstore.Application.Abstractions.Repositories;
using Bookstore.Application.Common.Models;
using MediatR;

namespace Bookstore.Application.Autores.Queries;

public sealed record GetAllAutoresQuery(int Page = 1, int PageSize = 20) : IRequest<PagedResult<AutorDto>>;

public sealed class GetAllAutoresQueryHandler(IAutorRepository autores)
    : IRequestHandler<GetAllAutoresQuery, PagedResult<AutorDto>>
{
    public Task<PagedResult<AutorDto>> Handle(GetAllAutoresQuery request, CancellationToken cancellationToken)
    {
        return autores.GetAllAsync(request.Page, request.PageSize, cancellationToken);
    }
}
