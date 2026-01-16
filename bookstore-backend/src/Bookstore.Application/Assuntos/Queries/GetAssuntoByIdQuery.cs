using Bookstore.Application.Abstractions.Repositories;
using Bookstore.Application.Common.Exceptions;
using MediatR;

namespace Bookstore.Application.Assuntos.Queries;

public sealed record GetAssuntoByIdQuery(int CodAs) : IRequest<AssuntoDto>;

public sealed class GetAssuntoByIdQueryHandler(IAssuntoRepository assuntos)
    : IRequestHandler<GetAssuntoByIdQuery, AssuntoDto>
{
    public async Task<AssuntoDto> Handle(GetAssuntoByIdQuery request, CancellationToken cancellationToken)
    {
        var dto = await assuntos.GetByIdAsync(request.CodAs, cancellationToken);
        return dto ?? throw NotFoundException.For<Domain.Entities.Assunto>(request.CodAs);
    }
}
