using FluentValidation;

namespace Bookstore.Application.CanaisCompra.Commands.Validators;

public sealed class UpdateCanalCompraCommandValidator : AbstractValidator<UpdateCanalCompraCommand>
{
    public UpdateCanalCompraCommandValidator()
    {
        RuleFor(x => x.CodCanal).GreaterThan(0);
        RuleFor(x => x.Dto).NotNull();
        RuleFor(x => x.Dto.Nome).NotEmpty().MaximumLength(40);
    }
}
