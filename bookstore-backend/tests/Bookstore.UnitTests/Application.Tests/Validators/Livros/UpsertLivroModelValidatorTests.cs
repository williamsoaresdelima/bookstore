using System.Collections.Generic;
using Bookstore.Application.Livros;
using FluentAssertions;
using Xunit;

namespace Bookstore.UnitTests.Application.Tests.Validators.Livros;

public sealed class UpsertLivroModelValidatorTests
{
    [Fact]
    public void Validate_Should_Pass_When_ModelIsValid()
    {
        // Arrange
        var validator = new UpsertLivroModelValidator();
        var model = new UpsertLivroModel(
            "Domain-Driven Design",
            "Tech Books",
            2,
            "2020",
            [1, 2],
            [10],
            [new LivroPrecoInput(10, 59.90m)]
        );

        // Act
        var result = validator.Validate(model);

        // Assert
        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public void Validate_Should_Fail_When_RequiredFieldsAreInvalid()
    {
        // Arrange
        var validator = new UpsertLivroModelValidator();
        var model = new UpsertLivroModel(
            string.Empty,
            string.Empty,
            0,
            "20",
            [0],
            [0],
            [new LivroPrecoInput(0, -1m)]
        );

        // Act
        var result = validator.Validate(model);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Titulo");
        result.Errors.Should().Contain(e => e.PropertyName == "Editora");
        result.Errors.Should().Contain(e => e.PropertyName == "Edicao");
        result.Errors.Should().Contain(e => e.PropertyName == "AnoPublicacao");
        result.Errors.Should().Contain(e => e.PropertyName == "AutorIds[0]");
        result.Errors.Should().Contain(e => e.PropertyName == "AssuntoIds[0]");
        result.Errors.Should().Contain(e => e.PropertyName == "Precos[0].CanalCodCanal");
        result.Errors.Should().Contain(e => e.PropertyName == "Precos[0].Preco");
    }
}
