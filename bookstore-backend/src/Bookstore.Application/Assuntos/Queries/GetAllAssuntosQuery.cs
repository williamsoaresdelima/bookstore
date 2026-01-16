using Bookstore.Application.Abstractions.Repositories;
using Bookstore.Application.Common.Models;
using MediatR;

namespace Bookstore.Application.Assuntos.Queries;

public sealed record GetAllAssuntosQuery(int Page = 1, int PageSize = 20) : IRequest<PagedResult<AssuntoDto>>;

public sealed class GetAllAssuntosQueryHandler(IAssuntoRepository assuntos)
    : IRequestHandler<GetAllAssuntosQuery, PagedResult<AssuntoDto>>
{
    public Task<PagedResult<AssuntoDto>> Handle(GetAllAssuntosQuery request, CancellationToken cancellationToken)
    {
        return assuntos.GetAllAsync(request.Page, request.PageSize, cancellationToken);
    }
}
