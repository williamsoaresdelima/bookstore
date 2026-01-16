using Bookstore.Application.Abstractions.Repositories;
using MediatR;

namespace Bookstore.Application.Assuntos.Commands;

public sealed record CreateAssuntoCommand(CreateAssuntoDto Dto) : IRequest<AssuntoDto>;

public sealed class CreateAssuntoCommandHandler(IAssuntoRepository assuntos)
    : IRequestHandler<CreateAssuntoCommand, AssuntoDto>
{
    public Task<AssuntoDto> Handle(CreateAssuntoCommand request, CancellationToken cancellationToken)
    {
        return assuntos.CreateAsync(request.Dto.Descricao, cancellationToken);
    }
}
