using Bookstore.Application.Abstractions.Repositories;
using Bookstore.Application.Common.Exceptions;
using MediatR;

namespace Bookstore.Application.Livros.Queries;

public sealed record GetLivroByIdQuery(int CodL) : IRequest<LivroDto>;

public sealed class GetLivroByIdQueryHandler(ILivroRepository livros)
    : IRequestHandler<GetLivroByIdQuery, LivroDto>
{
    public async Task<LivroDto> Handle(GetLivroByIdQuery request, CancellationToken cancellationToken)
    {
        var dto = await livros.GetByIdAsync(request.CodL, cancellationToken);
        return dto ?? throw NotFoundException.For<Domain.Entities.Livro>(request.CodL);
    }
}
