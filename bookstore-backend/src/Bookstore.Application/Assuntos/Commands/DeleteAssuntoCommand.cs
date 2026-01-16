using Bookstore.Application.Abstractions.Repositories;
using Bookstore.Application.Common.Exceptions;
using MediatR;

namespace Bookstore.Application.Assuntos.Commands;

public sealed record DeleteAssuntoCommand(int CodAs) : IRequest;

public sealed class DeleteAssuntoCommandHandler(IAssuntoRepository assuntos)
    : IRequestHandler<DeleteAssuntoCommand>
{
    public async Task Handle(DeleteAssuntoCommand request, CancellationToken cancellationToken)
    {
        var deleted = await assuntos.DeleteAsync(request.CodAs, cancellationToken);
        if (!deleted)
        {
            throw NotFoundException.For<Domain.Entities.Assunto>(request.CodAs);
        }
    }
}
