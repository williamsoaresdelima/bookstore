using FluentValidation;

namespace Bookstore.Application.Assuntos.Commands.Validators;

public sealed class CreateAssuntoCommandValidator : AbstractValidator<CreateAssuntoCommand>
{
    public CreateAssuntoCommandValidator()
    {
        RuleFor(x => x.Dto).NotNull();
        RuleFor(x => x.Dto.Descricao).NotEmpty().MaximumLength(20);
    }
}
