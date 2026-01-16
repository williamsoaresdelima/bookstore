using Bookstore.Application.Livros.Commands;
using Bookstore.Application.Livros.Commands.Validators;
using FluentAssertions;
using Xunit;

namespace Bookstore.UnitTests.Application.Tests.Validators.Livros;

public sealed class DeleteLivroCommandValidatorTests
{
    [Fact]
    public void Validate_Should_Pass_When_CommandIsValid()
    {
        // Arrange
        var validator = new DeleteLivroCommandValidator();
        var command = new DeleteLivroCommand(1);

        // Act
        var result = validator.Validate(command);

        // Assert
        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public void Validate_Should_Fail_When_CodLIsInvalid()
    {
        // Arrange
        var validator = new DeleteLivroCommandValidator();
        var command = new DeleteLivroCommand(0);

        // Act
        var result = validator.Validate(command);

        // Assert
        result.IsValid.Should().BeFalse();
    }
}
