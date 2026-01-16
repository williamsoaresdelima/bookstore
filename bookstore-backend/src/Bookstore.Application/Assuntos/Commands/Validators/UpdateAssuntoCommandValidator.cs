using FluentValidation;

namespace Bookstore.Application.Assuntos.Commands.Validators;

public sealed class UpdateAssuntoCommandValidator : AbstractValidator<UpdateAssuntoCommand>
{
    public UpdateAssuntoCommandValidator()
    {
        RuleFor(x => x.CodAs).GreaterThan(0);
        RuleFor(x => x.Dto).NotNull();
        RuleFor(x => x.Dto.Descricao).NotEmpty().MaximumLength(20);
    }
}
