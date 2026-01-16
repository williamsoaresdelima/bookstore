using Bookstore.Application.Abstractions.Repositories;
using Bookstore.Application.Common.Exceptions;
using MediatR;

namespace Bookstore.Application.CanaisCompra.Commands;

public sealed record CreateCanalCompraCommand(CreateCanalCompraDto Dto) : IRequest<CanalCompraDto>;

public sealed class CreateCanalCompraCommandHandler(ICanalCompraRepository canais)
    : IRequestHandler<CreateCanalCompraCommand, CanalCompraDto>
{
    public async Task<CanalCompraDto> Handle(CreateCanalCompraCommand request, CancellationToken cancellationToken)
    {
        var name = request.Dto.Nome.Trim();
        var nameExists = await canais.NameExistsAsync(name, excludingCodCanal: null, cancellationToken);
        if (nameExists)
        {
            throw new ConflictException($"CanalCompra com nome '{name}' já existe.");
        }

        return await canais.CreateAsync(name, cancellationToken);
    }
}
