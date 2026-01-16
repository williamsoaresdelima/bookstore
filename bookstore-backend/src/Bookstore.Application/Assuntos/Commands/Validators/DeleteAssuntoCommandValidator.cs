using FluentValidation;

namespace Bookstore.Application.Assuntos.Commands.Validators;

public sealed class DeleteAssuntoCommandValidator : AbstractValidator<DeleteAssuntoCommand>
{
    public DeleteAssuntoCommandValidator()
    {
        RuleFor(x => x.CodAs).GreaterThan(0);
    }
}
