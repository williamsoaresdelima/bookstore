using Bookstore.Application.Abstractions.Repositories;
using Bookstore.Application.Common.Exceptions;
using MediatR;

namespace Bookstore.Application.Livros.Commands;

public sealed record CreateLivroCommand(CreateLivroDto Dto) : IRequest<LivroDto>;

public sealed class CreateLivroCommandHandler(
    ILivroRepository livros,
    IAutorRepository autores,
    IAssuntoRepository assuntos,
    ICanalCompraRepository canais)
    : IRequestHandler<CreateLivroCommand, LivroDto>
{
    public async Task<LivroDto> Handle(CreateLivroCommand request, CancellationToken cancellationToken)
    {
        var model = ToModel(request.Dto);
        await EnsureReferencesExist(model, cancellationToken);

        return await livros.CreateAsync(model, cancellationToken);
    }

    private static UpsertLivroModel ToModel(CreateLivroDto dto) => new(
        dto.Titulo,
        dto.Editora,
        dto.Edicao,
        dto.AnoPublicacao,
        dto.AutorIds,
        dto.AssuntoIds,
        dto.Precos
    );

    private async Task EnsureReferencesExist(UpsertLivroModel model, CancellationToken cancellationToken)
    {
        var autorIds = model.AutorIds.Distinct().ToArray();
        var assuntoIds = model.AssuntoIds.Distinct().ToArray();
        var canalIds = model.Precos.Select(p => p.CanalCodCanal).Distinct().ToArray();

        if (autorIds.Length > 0)
        {
            var found = await autores.CountExistingAsync(autorIds, cancellationToken);
            if (found != autorIds.Length)
            {
                throw new NotFoundException("Um ou mais autores informados não existem.");
            }
        }

        if (assuntoIds.Length > 0)
        {
            var found = await assuntos.CountExistingAsync(assuntoIds, cancellationToken);
            if (found != assuntoIds.Length)
            {
                throw new NotFoundException("Um ou mais assuntos informados não existem.");
            }
        }

        if (canalIds.Length > 0)
        {
            var found = await canais.CountExistingAsync(canalIds, cancellationToken);
            if (found != canalIds.Length)
            {
                throw new NotFoundException("Um ou mais canais de compra informados não existem.");
            }
        }
    }
}
