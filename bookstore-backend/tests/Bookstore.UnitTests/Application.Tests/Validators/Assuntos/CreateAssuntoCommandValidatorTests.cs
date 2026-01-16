using Bookstore.Application.Assuntos;
using Bookstore.Application.Assuntos.Commands;
using Bookstore.Application.Assuntos.Commands.Validators;
using FluentAssertions;
using Xunit;

namespace Bookstore.UnitTests.Application.Tests.Validators.Assuntos;

public sealed class CreateAssuntoCommandValidatorTests
{
    [Fact]
    public void Validate_Should_Pass_When_CommandIsValid()
    {
        // Arrange
        var validator = new CreateAssuntoCommandValidator();
        var command = new CreateAssuntoCommand(new CreateAssuntoDto("Arquitetura"));

        // Act
        var result = validator.Validate(command);

        // Assert
        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public void Validate_Should_Fail_When_DescricaoIsEmpty()
    {
        // Arrange
        var validator = new CreateAssuntoCommandValidator();
        var command = new CreateAssuntoCommand(new CreateAssuntoDto(string.Empty));

        // Act
        var result = validator.Validate(command);

        // Assert
        result.IsValid.Should().BeFalse();
    }
}
