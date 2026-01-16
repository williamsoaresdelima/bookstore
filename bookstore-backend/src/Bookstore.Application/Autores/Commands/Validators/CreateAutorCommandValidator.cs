using FluentValidation;

namespace Bookstore.Application.Autores.Commands.Validators;

public sealed class CreateAutorCommandValidator : AbstractValidator<CreateAutorCommand>
{
    public CreateAutorCommandValidator()
    {
        RuleFor(x => x.Dto).NotNull();
        RuleFor(x => x.Dto.Nome).NotEmpty().MaximumLength(40);
    }
}
