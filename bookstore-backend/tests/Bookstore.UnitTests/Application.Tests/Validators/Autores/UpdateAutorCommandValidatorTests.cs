using Bookstore.Application.Autores;
using Bookstore.Application.Autores.Commands;
using Bookstore.Application.Autores.Commands.Validators;
using FluentAssertions;
using Xunit;

namespace Bookstore.UnitTests.Application.Tests.Validators.Autores;

public sealed class UpdateAutorCommandValidatorTests
{
    [Fact]
    public void Validate_Should_Pass_When_CommandIsValid()
    {
        // Arrange
        var validator = new UpdateAutorCommandValidator();
        var command = new UpdateAutorCommand(1, new UpdateAutorDto("Autor"));

        // Act
        var result = validator.Validate(command);

        // Assert
        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public void Validate_Should_Fail_When_Invalid()
    {
        // Arrange
        var validator = new UpdateAutorCommandValidator();
        var command = new UpdateAutorCommand(0, new UpdateAutorDto(string.Empty));

        // Act
        var result = validator.Validate(command);

        // Assert
        result.IsValid.Should().BeFalse();
    }
}
