using FluentValidation;

namespace Bookstore.Application.Autores.Commands.Validators;

public sealed class DeleteAutorCommandValidator : AbstractValidator<DeleteAutorCommand>
{
    public DeleteAutorCommandValidator()
    {
        RuleFor(x => x.CodAu).GreaterThan(0);
    }
}
