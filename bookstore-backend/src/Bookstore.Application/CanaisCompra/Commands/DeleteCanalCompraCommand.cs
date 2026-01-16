using Bookstore.Application.Abstractions.Repositories;
using Bookstore.Application.Common.Exceptions;
using MediatR;

namespace Bookstore.Application.CanaisCompra.Commands;

public sealed record DeleteCanalCompraCommand(int CodCanal) : IRequest;

public sealed class DeleteCanalCompraCommandHandler(ICanalCompraRepository canais)
    : IRequestHandler<DeleteCanalCompraCommand>
{
    public async Task Handle(DeleteCanalCompraCommand request, CancellationToken cancellationToken)
    {
        var deleted = await canais.DeleteAsync(request.CodCanal, cancellationToken);
        if (!deleted)
        {
            throw NotFoundException.For<Domain.Entities.CanalCompra>(request.CodCanal);
        }
    }
}
