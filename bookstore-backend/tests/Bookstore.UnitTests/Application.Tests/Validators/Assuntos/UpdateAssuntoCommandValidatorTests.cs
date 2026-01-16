using Bookstore.Application.Assuntos;
using Bookstore.Application.Assuntos.Commands;
using Bookstore.Application.Assuntos.Commands.Validators;
using FluentAssertions;
using Xunit;

namespace Bookstore.UnitTests.Application.Tests.Validators.Assuntos;

public sealed class UpdateAssuntoCommandValidatorTests
{
    [Fact]
    public void Validate_Should_Pass_When_CommandIsValid()
    {
        // Arrange
        var validator = new UpdateAssuntoCommandValidator();
        var command = new UpdateAssuntoCommand(1, new UpdateAssuntoDto("Arquitetura"));

        // Act
        var result = validator.Validate(command);

        // Assert
        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public void Validate_Should_Fail_When_Invalid()
    {
        // Arrange
        var validator = new UpdateAssuntoCommandValidator();
        var command = new UpdateAssuntoCommand(0, new UpdateAssuntoDto(string.Empty));

        // Act
        var result = validator.Validate(command);

        // Assert
        result.IsValid.Should().BeFalse();
    }
}
