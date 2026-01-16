using FluentValidation;

namespace Bookstore.Application.CanaisCompra.Commands.Validators;

public sealed class CreateCanalCompraCommandValidator : AbstractValidator<CreateCanalCompraCommand>
{
    public CreateCanalCompraCommandValidator()
    {
        RuleFor(x => x.Dto).NotNull();
        RuleFor(x => x.Dto.Nome).NotEmpty().MaximumLength(40);
    }
}
