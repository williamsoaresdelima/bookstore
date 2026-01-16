using FluentValidation;

namespace Bookstore.Application.Livros;

public sealed class UpsertLivroModelValidator : AbstractValidator<UpsertLivroModel>
{
    public UpsertLivroModelValidator()
    {
        RuleFor(x => x.Titulo).NotEmpty().MaximumLength(40);
        RuleFor(x => x.Editora).NotEmpty().MaximumLength(40);
        RuleFor(x => x.Edicao).GreaterThan(0);
        RuleFor(x => x.AnoPublicacao).NotEmpty().Length(4);

        RuleForEach(x => x.AutorIds).GreaterThan(0);
        RuleForEach(x => x.AssuntoIds).GreaterThan(0);

        RuleForEach(x => x.Precos).SetValidator(new LivroPrecoInputValidator());
    }
}

public sealed class LivroPrecoInputValidator : AbstractValidator<LivroPrecoInput>
{
    public LivroPrecoInputValidator()
    {
        RuleFor(x => x.CanalCodCanal).GreaterThan(0);
        RuleFor(x => x.Preco).GreaterThanOrEqualTo(0);
    }
}
