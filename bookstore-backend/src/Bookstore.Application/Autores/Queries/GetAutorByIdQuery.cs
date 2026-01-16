using Bookstore.Application.Abstractions.Repositories;
using Bookstore.Application.Common.Exceptions;
using MediatR;

namespace Bookstore.Application.Autores.Queries;

public sealed record GetAutorByIdQuery(int CodAu) : IRequest<AutorDto>;

public sealed class GetAutorByIdQueryHandler(IAutorRepository autores)
    : IRequestHandler<GetAutorByIdQuery, AutorDto>
{
    public async Task<AutorDto> Handle(GetAutorByIdQuery request, CancellationToken cancellationToken)
    {
        var dto = await autores.GetByIdAsync(request.CodAu, cancellationToken);
        return dto ?? throw NotFoundException.For<Domain.Entities.Autor>(request.CodAu);
    }
}
