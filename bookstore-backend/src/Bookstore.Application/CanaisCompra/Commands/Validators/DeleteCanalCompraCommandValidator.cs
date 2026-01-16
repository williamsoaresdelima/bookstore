using FluentValidation;

namespace Bookstore.Application.CanaisCompra.Commands.Validators;

public sealed class DeleteCanalCompraCommandValidator : AbstractValidator<DeleteCanalCompraCommand>
{
    public DeleteCanalCompraCommandValidator()
    {
        RuleFor(x => x.CodCanal).GreaterThan(0);
    }
}
