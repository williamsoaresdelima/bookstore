using FluentValidation;

namespace Bookstore.Application.Livros.Commands.Validators;

public sealed class DeleteLivroCommandValidator : AbstractValidator<DeleteLivroCommand>
{
    public DeleteLivroCommandValidator()
    {
        RuleFor(x => x.CodL).GreaterThan(0);
    }
}
