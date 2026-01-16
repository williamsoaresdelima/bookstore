using Bookstore.Application.Abstractions.Repositories;
using Bookstore.Application.Common.Exceptions;
using MediatR;

namespace Bookstore.Application.Livros.Commands;

public sealed record DeleteLivroCommand(int CodL) : IRequest;

public sealed class DeleteLivroCommandHandler(ILivroRepository livros) : IRequestHandler<DeleteLivroCommand>
{
    public async Task Handle(DeleteLivroCommand request, CancellationToken cancellationToken)
    {
        var deleted = await livros.DeleteAsync(request.CodL, cancellationToken);
        if (!deleted)
        {
            throw NotFoundException.For<Domain.Entities.Livro>(request.CodL);
        }
    }
}
