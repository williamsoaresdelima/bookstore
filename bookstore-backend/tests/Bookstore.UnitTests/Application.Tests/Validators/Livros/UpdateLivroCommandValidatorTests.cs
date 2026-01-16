using Bookstore.Application.Livros;
using Bookstore.Application.Livros.Commands;
using Bookstore.Application.Livros.Commands.Validators;
using FluentAssertions;
using Xunit;

namespace Bookstore.UnitTests.Application.Tests.Validators.Livros;

public sealed class UpdateLivroCommandValidatorTests
{
    [Fact]
    public void Validate_Should_Pass_When_CommandIsValid()
    {
        // Arrange
        var validator = new UpdateLivroCommandValidator();
        var command = new UpdateLivroCommand(1, new UpdateLivroDto(
            "DDD",
            "Tech",
            1,
            "2020",
            [1],
            [2],
            [new LivroPrecoInput(3, 39.90m)]
        ));

        // Act
        var result = validator.Validate(command);

        // Assert
        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public void Validate_Should_Fail_When_CommandIsInvalid()
    {
        // Arrange
        var validator = new UpdateLivroCommandValidator();
        var command = new UpdateLivroCommand(0, new UpdateLivroDto(
            string.Empty,
            string.Empty,
            0,
            "20",
            [0],
            [0],
            [new LivroPrecoInput(0, -1m)]
        ));

        // Act
        var result = validator.Validate(command);

        // Assert
        result.IsValid.Should().BeFalse();
    }
}
