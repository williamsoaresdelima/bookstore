using FluentValidation;

namespace Bookstore.Application.Autores.Commands.Validators;

public sealed class UpdateAutorCommandValidator : AbstractValidator<UpdateAutorCommand>
{
    public UpdateAutorCommandValidator()
    {
        RuleFor(x => x.CodAu).GreaterThan(0);
        RuleFor(x => x.Dto).NotNull();
        RuleFor(x => x.Dto.Nome).NotEmpty().MaximumLength(40);
    }
}
