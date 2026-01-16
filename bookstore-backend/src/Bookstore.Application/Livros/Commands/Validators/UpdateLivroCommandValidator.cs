using Bookstore.Application.Livros;
using FluentValidation;

namespace Bookstore.Application.Livros.Commands.Validators;

public sealed class UpdateLivroCommandValidator : AbstractValidator<UpdateLivroCommand>
{
    public UpdateLivroCommandValidator()
    {
        RuleFor(x => x.CodL).GreaterThan(0);
        RuleFor(x => x.Dto).NotNull();

        RuleFor(x => x.Dto.Titulo).NotEmpty().MaximumLength(40);
        RuleFor(x => x.Dto.Editora).NotEmpty().MaximumLength(40);
        RuleFor(x => x.Dto.Edicao).GreaterThan(0);
        RuleFor(x => x.Dto.AnoPublicacao).NotEmpty().Length(4);

        RuleFor(x => x.Dto.AutorIds).NotNull();
        RuleForEach(x => x.Dto.AutorIds).GreaterThan(0);

        RuleFor(x => x.Dto.AssuntoIds).NotNull();
        RuleForEach(x => x.Dto.AssuntoIds).GreaterThan(0);

        RuleFor(x => x.Dto.Precos).NotNull();
        RuleForEach(x => x.Dto.Precos).NotNull().SetValidator(new LivroPrecoInputValidator());
    }
}
