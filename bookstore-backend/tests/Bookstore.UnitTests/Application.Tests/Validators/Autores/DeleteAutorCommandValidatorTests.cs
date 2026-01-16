using Bookstore.Application.Autores.Commands;
using Bookstore.Application.Autores.Commands.Validators;
using FluentAssertions;
using Xunit;

namespace Bookstore.UnitTests.Application.Tests.Validators.Autores;

public sealed class DeleteAutorCommandValidatorTests
{
    [Fact]
    public void Validate_Should_Pass_When_CommandIsValid()
    {
        // Arrange
        var validator = new DeleteAutorCommandValidator();
        var command = new DeleteAutorCommand(1);

        // Act
        var result = validator.Validate(command);

        // Assert
        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public void Validate_Should_Fail_When_CodAuIsInvalid()
    {
        // Arrange
        var validator = new DeleteAutorCommandValidator();
        var command = new DeleteAutorCommand(0);

        // Act
        var result = validator.Validate(command);

        // Assert
        result.IsValid.Should().BeFalse();
    }
}
