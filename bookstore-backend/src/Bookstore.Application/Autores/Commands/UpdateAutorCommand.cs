using Bookstore.Application.Abstractions.Repositories;
using Bookstore.Application.Common.Exceptions;
using MediatR;

namespace Bookstore.Application.Autores.Commands;

public sealed record UpdateAutorCommand(int CodAu, UpdateAutorDto Dto) : IRequest<AutorDto>;

public sealed class UpdateAutorCommandHandler(IAutorRepository autores)
    : IRequestHandler<UpdateAutorCommand, AutorDto>
{
    public async Task<AutorDto> Handle(UpdateAutorCommand request, CancellationToken cancellationToken)
    {
        var dto = await autores.UpdateAsync(request.CodAu, request.Dto.Nome, cancellationToken);
        return dto ?? throw NotFoundException.For<Domain.Entities.Autor>(request.CodAu);
    }
}
