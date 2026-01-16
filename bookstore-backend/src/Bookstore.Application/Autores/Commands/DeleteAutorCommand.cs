using Bookstore.Application.Abstractions.Repositories;
using Bookstore.Application.Common.Exceptions;
using MediatR;

namespace Bookstore.Application.Autores.Commands;

public sealed record DeleteAutorCommand(int CodAu) : IRequest;

public sealed class DeleteAutorCommandHandler(IAutorRepository autores) : IRequestHandler<DeleteAutorCommand>
{
    public async Task Handle(DeleteAutorCommand request, CancellationToken cancellationToken)
    {
        var deleted = await autores.DeleteAsync(request.CodAu, cancellationToken);
        if (!deleted)
        {
            throw NotFoundException.For<Domain.Entities.Autor>(request.CodAu);
        }
    }
}
