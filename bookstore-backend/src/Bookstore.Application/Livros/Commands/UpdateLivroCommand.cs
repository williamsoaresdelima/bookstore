using Bookstore.Application.Abstractions.Repositories;
using Bookstore.Application.Common.Exceptions;
using MediatR;

namespace Bookstore.Application.Livros.Commands;

public sealed record UpdateLivroCommand(int CodL, UpdateLivroDto Dto) : IRequest<LivroDto>;

public sealed class UpdateLivroCommandHandler(
    ILivroRepository livros,
    IAutorRepository autores,
    IAssuntoRepository assuntos,
    ICanalCompraRepository canais)
    : IRequestHandler<UpdateLivroCommand, LivroDto>
{
    public async Task<LivroDto> Handle(UpdateLivroCommand request, CancellationToken cancellationToken)
    {
        var model = ToModel(request.Dto);
        await EnsureReferencesExist(model, cancellationToken);

        var dto = await livros.UpdateAsync(request.CodL, model, cancellationToken);
        return dto ?? throw NotFoundException.For<Domain.Entities.Livro>(request.CodL);
    }

    private static UpsertLivroModel ToModel(UpdateLivroDto dto) => new(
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
