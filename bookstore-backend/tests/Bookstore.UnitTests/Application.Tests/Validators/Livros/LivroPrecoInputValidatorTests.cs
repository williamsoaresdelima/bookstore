using Bookstore.Application.Livros;
using FluentAssertions;
using Xunit;

namespace Bookstore.UnitTests.Application.Tests.Validators.Livros;

public sealed class LivroPrecoInputValidatorTests
{
    [Fact]
    public void Validate_Should_Pass_When_InputIsValid()
    {
        // Arrange
        var validator = new LivroPrecoInputValidator();
        var input = new LivroPrecoInput(10, 29.90m);

        // Act
        var result = validator.Validate(input);

        // Assert
        result.IsValid.Should().BeTrue();
    }

    [Theory]
    [InlineData(0, 10)]
    [InlineData(-1, 10)]
    public void Validate_Should_Fail_When_CanalIsInvalid(int canalCodCanal, decimal preco)
    {
        // Arrange
        var validator = new LivroPrecoInputValidator();
        var input = new LivroPrecoInput(canalCodCanal, preco);

        // Act
        var result = validator.Validate(input);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().ContainSingle(e => e.PropertyName == "CanalCodCanal");
    }

    [Theory]
    [InlineData(-0.01)]
    [InlineData(-10)]
    public void Validate_Should_Fail_When_PrecoIsNegative(decimal preco)
    {
        // Arrange
        var validator = new LivroPrecoInputValidator();
        var input = new LivroPrecoInput(10, preco);

        // Act
        var result = validator.Validate(input);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().ContainSingle(e => e.PropertyName == "Preco");
    }
}
