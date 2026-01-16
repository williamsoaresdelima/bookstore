using Bookstore.Application.Abstractions.Repositories;
using MediatR;

namespace Bookstore.Application.Autores.Commands;

public sealed record CreateAutorCommand(CreateAutorDto Dto) : IRequest<AutorDto>;

public sealed class CreateAutorCommandHandler(IAutorRepository autores)
    : IRequestHandler<CreateAutorCommand, AutorDto>
{
    public Task<AutorDto> Handle(CreateAutorCommand request, CancellationToken cancellationToken)
    {
        return autores.CreateAsync(request.Dto.Nome, cancellationToken);
    }
}
