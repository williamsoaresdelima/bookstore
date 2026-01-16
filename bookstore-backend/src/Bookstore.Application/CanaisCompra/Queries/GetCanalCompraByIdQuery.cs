using Bookstore.Application.Abstractions.Repositories;
using Bookstore.Application.Common.Exceptions;
using MediatR;

namespace Bookstore.Application.CanaisCompra.Queries;

public sealed record GetCanalCompraByIdQuery(int CodCanal) : IRequest<CanalCompraDto>;

public sealed class GetCanalCompraByIdQueryHandler(ICanalCompraRepository canais)
    : IRequestHandler<GetCanalCompraByIdQuery, CanalCompraDto>
{
    public async Task<CanalCompraDto> Handle(GetCanalCompraByIdQuery request, CancellationToken cancellationToken)
    {
        var dto = await canais.GetByIdAsync(request.CodCanal, cancellationToken);
        return dto ?? throw NotFoundException.For<Domain.Entities.CanalCompra>(request.CodCanal);
    }
}
