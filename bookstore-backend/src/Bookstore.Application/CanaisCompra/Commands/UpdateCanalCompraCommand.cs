using Bookstore.Application.Abstractions.Repositories;
using Bookstore.Application.Common.Exceptions;
using MediatR;

namespace Bookstore.Application.CanaisCompra.Commands;

public sealed record UpdateCanalCompraCommand(int CodCanal, UpdateCanalCompraDto Dto) : IRequest<CanalCompraDto>;

public sealed class UpdateCanalCompraCommandHandler(ICanalCompraRepository canais)
    : IRequestHandler<UpdateCanalCompraCommand, CanalCompraDto>
{
    public async Task<CanalCompraDto> Handle(UpdateCanalCompraCommand request, CancellationToken cancellationToken)
    {
        var name = request.Dto.Nome.Trim();
        var nameExists = await canais.NameExistsAsync(name, excludingCodCanal: request.CodCanal, cancellationToken);
        if (nameExists)
        {
            throw new ConflictException($"CanalCompra com nome '{name}' já existe.");
        }

        var dto = await canais.UpdateAsync(request.CodCanal, name, cancellationToken);
        return dto ?? throw NotFoundException.For<Domain.Entities.CanalCompra>(request.CodCanal);
    }
}
