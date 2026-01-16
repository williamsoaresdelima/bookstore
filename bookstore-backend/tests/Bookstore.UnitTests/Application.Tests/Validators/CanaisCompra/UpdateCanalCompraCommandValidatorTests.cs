using Bookstore.Application.CanaisCompra;
using Bookstore.Application.CanaisCompra.Commands;
using Bookstore.Application.CanaisCompra.Commands.Validators;
using FluentAssertions;
using Xunit;

namespace Bookstore.UnitTests.Application.Tests.Validators.CanaisCompra;

public sealed class UpdateCanalCompraCommandValidatorTests
{
    [Fact]
    public void Validate_Should_Pass_When_CommandIsValid()
    {
        // Arrange
        var validator = new UpdateCanalCompraCommandValidator();
        var command = new UpdateCanalCompraCommand(1, new UpdateCanalCompraDto("Online"));

        // Act
        var result = validator.Validate(command);

        // Assert
        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public void Validate_Should_Fail_When_Invalid()
    {
        // Arrange
        var validator = new UpdateCanalCompraCommandValidator();
        var command = new UpdateCanalCompraCommand(0, new UpdateCanalCompraDto(string.Empty));

        // Act
        var result = validator.Validate(command);

        // Assert
        result.IsValid.Should().BeFalse();
    }
}
