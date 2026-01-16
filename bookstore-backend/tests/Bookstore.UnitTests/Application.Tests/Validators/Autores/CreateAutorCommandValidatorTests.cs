using Bookstore.Application.Autores;
using Bookstore.Application.Autores.Commands;
using Bookstore.Application.Autores.Commands.Validators;
using FluentAssertions;
using Xunit;

namespace Bookstore.UnitTests.Application.Tests.Validators.Autores;

public sealed class CreateAutorCommandValidatorTests
{
    [Fact]
    public void Validate_Should_Pass_When_CommandIsValid()
    {
        // Arrange
        var validator = new CreateAutorCommandValidator();
        var command = new CreateAutorCommand(new CreateAutorDto("Autor"));

        // Act
        var result = validator.Validate(command);

        // Assert
        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public void Validate_Should_Fail_When_NomeIsEmpty()
    {
        // Arrange
        var validator = new CreateAutorCommandValidator();
        var command = new CreateAutorCommand(new CreateAutorDto(string.Empty));

        // Act
        var result = validator.Validate(command);

        // Assert
        result.IsValid.Should().BeFalse();
    }
}
