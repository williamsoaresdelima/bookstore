using Bookstore.Application.CanaisCompra;
using Bookstore.Application.CanaisCompra.Commands;
using Bookstore.Application.CanaisCompra.Commands.Validators;
using FluentAssertions;
using Xunit;

namespace Bookstore.UnitTests.Application.Tests.Validators.CanaisCompra;

public sealed class CreateCanalCompraCommandValidatorTests
{
    [Fact]
    public void Validate_Should_Pass_When_CommandIsValid()
    {
        // Arrange
        var validator = new CreateCanalCompraCommandValidator();
        var command = new CreateCanalCompraCommand(new CreateCanalCompraDto("Online"));

        // Act
        var result = validator.Validate(command);

        // Assert
        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public void Validate_Should_Fail_When_NomeIsEmpty()
    {
        // Arrange
        var validator = new CreateCanalCompraCommandValidator();
        var command = new CreateCanalCompraCommand(new CreateCanalCompraDto(string.Empty));

        // Act
        var result = validator.Validate(command);

        // Assert
        result.IsValid.Should().BeFalse();
    }
}
