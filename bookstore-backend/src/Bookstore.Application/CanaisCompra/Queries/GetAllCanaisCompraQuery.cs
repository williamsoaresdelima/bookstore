using Bookstore.Application.Abstractions.Repositories;
using Bookstore.Application.Common.Models;
using MediatR;

namespace Bookstore.Application.CanaisCompra.Queries;

public sealed record GetAllCanaisCompraQuery(int Page = 1, int PageSize = 20) : IRequest<PagedResult<CanalCompraDto>>;

public sealed class GetAllCanaisCompraQueryHandler(ICanalCompraRepository canais)
    : IRequestHandler<GetAllCanaisCompraQuery, PagedResult<CanalCompraDto>>
{
    public Task<PagedResult<CanalCompraDto>> Handle(GetAllCanaisCompraQuery request, CancellationToken cancellationToken)
    {
        return canais.GetAllAsync(request.Page, request.PageSize, cancellationToken);
    }
}
