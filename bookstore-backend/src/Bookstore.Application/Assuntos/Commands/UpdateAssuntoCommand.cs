using Bookstore.Application.Abstractions.Repositories;
using Bookstore.Application.Common.Exceptions;
using MediatR;

namespace Bookstore.Application.Assuntos.Commands;

public sealed record UpdateAssuntoCommand(int CodAs, UpdateAssuntoDto Dto) : IRequest<AssuntoDto>;

public sealed class UpdateAssuntoCommandHandler(IAssuntoRepository assuntos)
    : IRequestHandler<UpdateAssuntoCommand, AssuntoDto>
{
    public async Task<AssuntoDto> Handle(UpdateAssuntoCommand request, CancellationToken cancellationToken)
    {
        var dto = await assuntos.UpdateAsync(request.CodAs, request.Dto.Descricao, cancellationToken);
        return dto ?? throw NotFoundException.For<Domain.Entities.Assunto>(request.CodAs);
    }
}
