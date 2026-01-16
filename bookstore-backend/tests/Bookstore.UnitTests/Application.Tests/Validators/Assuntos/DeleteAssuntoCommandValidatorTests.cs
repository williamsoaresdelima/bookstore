using Bookstore.Application.Assuntos.Commands;
using Bookstore.Application.Assuntos.Commands.Validators;
using FluentAssertions;
using Xunit;

namespace Bookstore.UnitTests.Application.Tests.Validators.Assuntos;

public sealed class DeleteAssuntoCommandValidatorTests
{
    [Fact]
    public void Validate_Should_Pass_When_CommandIsValid()
    {
        // Arrange
        var validator = new DeleteAssuntoCommandValidator();
        var command = new DeleteAssuntoCommand(1);

        // Act
        var result = validator.Validate(command);

        // Assert
        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public void Validate_Should_Fail_When_CodAsIsInvalid()
    {
        // Arrange
        var validator = new DeleteAssuntoCommandValidator();
        var command = new DeleteAssuntoCommand(0);

        // Act
        var result = validator.Validate(command);

        // Assert
        result.IsValid.Should().BeFalse();
    }
}
