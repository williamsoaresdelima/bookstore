using Bookstore.Application.CanaisCompra.Commands;
using Bookstore.Application.CanaisCompra.Commands.Validators;
using FluentAssertions;
using Xunit;

namespace Bookstore.UnitTests.Application.Tests.Validators.CanaisCompra;

public sealed class DeleteCanalCompraCommandValidatorTests
{
    [Fact]
    public void Validate_Should_Pass_When_CommandIsValid()
    {
        // Arrange
        var validator = new DeleteCanalCompraCommandValidator();
        var command = new DeleteCanalCompraCommand(1);

        // Act
        var result = validator.Validate(command);

        // Assert
        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public void Validate_Should_Fail_When_CodCanalIsInvalid()
    {
        // Arrange
        var validator = new DeleteCanalCompraCommandValidator();
        var command = new DeleteCanalCompraCommand(0);

        // Act
        var result = validator.Validate(command);

        // Assert
        result.IsValid.Should().BeFalse();
    }
}
