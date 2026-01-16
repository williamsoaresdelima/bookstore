using System.Linq;
using Bookstore.Application.Abstractions.Repositories;
using Bookstore.Application.Common.Exceptions;
using Bookstore.Application.Livros;
using Bookstore.Application.Livros.Commands;
using FluentAssertions;
using Moq;
using Xunit;

namespace Bookstore.UnitTests.Application.Tests.Commands.Livros;

public sealed class UpdateLivroCommandHandlerTests
{
    [Fact]
    public async Task Handle_Should_UpdateLivro_When_ReferencesExist()
    {
        // Arrange
        var cancellationToken = CancellationToken.None;
        var livros = new Mock<ILivroRepository>();
        var autores = new Mock<IAutorRepository>();
        var assuntos = new Mock<IAssuntoRepository>();
        var canais = new Mock<ICanalCompraRepository>();

        var dto = new UpdateLivroDto(
            "Domain Modeling",
            "Tech Books",
            3,
            "2022",
            [1, 2],
            [10],
            [new LivroPrecoInput(100, 79.90m)]
        );

        autores.Setup(r => r.CountExistingAsync(It.IsAny<IReadOnlyCollection<int>>(), cancellationToken))
            .ReturnsAsync(dto.AutorIds.Count);
        assuntos.Setup(r => r.CountExistingAsync(It.IsAny<IReadOnlyCollection<int>>(), cancellationToken))
            .ReturnsAsync(dto.AssuntoIds.Count);
        canais.Setup(r => r.CountExistingAsync(It.IsAny<IReadOnlyCollection<int>>(), cancellationToken))
            .ReturnsAsync(dto.Precos.Select(p => p.CanalCodCanal).Distinct().Count());

        var expected = new LivroDto(
            10,
            dto.Titulo,
            dto.Editora,
            dto.Edicao,
            dto.AnoPublicacao,
            [new LivroAutorDto(1, "Autor 1")],
            [new LivroAssuntoDto(10, "Assunto 1")],
            [new LivroPrecoDto(100, "Online", 79.90m)]
        );

        livros.Setup(r => r.UpdateAsync(10, It.Is<UpsertLivroModel>(model =>
                model.Titulo == dto.Titulo
                && model.Editora == dto.Editora
                && model.Edicao == dto.Edicao
                && model.AnoPublicacao == dto.AnoPublicacao
                && model.AutorIds.SequenceEqual(dto.AutorIds)
                && model.AssuntoIds.SequenceEqual(dto.AssuntoIds)
                && model.Precos.SequenceEqual(dto.Precos)),
            cancellationToken))
            .ReturnsAsync(expected);

        var handler = new UpdateLivroCommandHandler(livros.Object, autores.Object, assuntos.Object, canais.Object);
        var command = new UpdateLivroCommand(10, dto);

        // Act
        var result = await handler.Handle(command, cancellationToken);

        // Assert
        result.Should().Be(expected);
        livros.Verify(r => r.UpdateAsync(10, It.IsAny<UpsertLivroModel>(), cancellationToken), Times.Once);
    }

    [Fact]
    public async Task Handle_Should_ThrowNotFound_When_LivroDoesNotExist()
    {
        // Arrange
        var cancellationToken = CancellationToken.None;
        var livros = new Mock<ILivroRepository>();
        var autores = new Mock<IAutorRepository>();
        var assuntos = new Mock<IAssuntoRepository>();
        var canais = new Mock<ICanalCompraRepository>();

        var dto = new UpdateLivroDto(
            "Domain Modeling",
            "Tech Books",
            3,
            "2022",
            [1],
            [10],
            [new LivroPrecoInput(100, 79.90m)]
        );

        autores.Setup(r => r.CountExistingAsync(It.IsAny<IReadOnlyCollection<int>>(), cancellationToken))
            .ReturnsAsync(1);
        assuntos.Setup(r => r.CountExistingAsync(It.IsAny<IReadOnlyCollection<int>>(), cancellationToken))
            .ReturnsAsync(1);
        canais.Setup(r => r.CountExistingAsync(It.IsAny<IReadOnlyCollection<int>>(), cancellationToken))
            .ReturnsAsync(1);

        livros.Setup(r => r.UpdateAsync(10, It.IsAny<UpsertLivroModel>(), cancellationToken))
            .ReturnsAsync((LivroDto?)null);

        var handler = new UpdateLivroCommandHandler(livros.Object, autores.Object, assuntos.Object, canais.Object);
        var command = new UpdateLivroCommand(10, dto);

        // Act
        var act = () => handler.Handle(command, cancellationToken);

        // Assert
        await act.Should().ThrowAsync<NotFoundException>()
            .WithMessage("Livro '10' não encontrado.");
    }

    [Fact]
    public async Task Handle_Should_ThrowNotFound_When_AutorDoesNotExist()
    {
        // Arrange
        var cancellationToken = CancellationToken.None;
        var livros = new Mock<ILivroRepository>();
        var autores = new Mock<IAutorRepository>();
        var assuntos = new Mock<IAssuntoRepository>();
        var canais = new Mock<ICanalCompraRepository>();

        var dto = new UpdateLivroDto(
            "Domain Modeling",
            "Tech Books",
            3,
            "2022",
            [1],
            [10],
            [new LivroPrecoInput(100, 79.90m)]
        );

        autores.Setup(r => r.CountExistingAsync(It.IsAny<IReadOnlyCollection<int>>(), cancellationToken))
            .ReturnsAsync(0);

        var handler = new UpdateLivroCommandHandler(livros.Object, autores.Object, assuntos.Object, canais.Object);
        var command = new UpdateLivroCommand(10, dto);

        // Act
        var act = () => handler.Handle(command, cancellationToken);

        // Assert
        await act.Should().ThrowAsync<NotFoundException>()
            .WithMessage("Um ou mais autores informados não existem.");
        livros.Verify(r => r.UpdateAsync(10, It.IsAny<UpsertLivroModel>(), cancellationToken), Times.Never);
    }

    [Fact]
    public async Task Handle_Should_ThrowNotFound_When_AssuntoDoesNotExist()
    {
        // Arrange
        var cancellationToken = CancellationToken.None;
        var livros = new Mock<ILivroRepository>();
        var autores = new Mock<IAutorRepository>();
        var assuntos = new Mock<IAssuntoRepository>();
        var canais = new Mock<ICanalCompraRepository>();

        var dto = new UpdateLivroDto(
            "Domain Modeling",
            "Tech Books",
            3,
            "2022",
            [1],
            [10],
            [new LivroPrecoInput(100, 79.90m)]
        );

        autores.Setup(r => r.CountExistingAsync(It.IsAny<IReadOnlyCollection<int>>(), cancellationToken))
            .ReturnsAsync(1);
        assuntos.Setup(r => r.CountExistingAsync(It.IsAny<IReadOnlyCollection<int>>(), cancellationToken))
            .ReturnsAsync(0);

        var handler = new UpdateLivroCommandHandler(livros.Object, autores.Object, assuntos.Object, canais.Object);
        var command = new UpdateLivroCommand(10, dto);

        // Act
        var act = () => handler.Handle(command, cancellationToken);

        // Assert
        await act.Should().ThrowAsync<NotFoundException>()
            .WithMessage("Um ou mais assuntos informados não existem.");
        livros.Verify(r => r.UpdateAsync(10, It.IsAny<UpsertLivroModel>(), cancellationToken), Times.Never);
    }

    [Fact]
    public async Task Handle_Should_ThrowNotFound_When_CanalCompraDoesNotExist()
    {
        // Arrange
        var cancellationToken = CancellationToken.None;
        var livros = new Mock<ILivroRepository>();
        var autores = new Mock<IAutorRepository>();
        var assuntos = new Mock<IAssuntoRepository>();
        var canais = new Mock<ICanalCompraRepository>();

        var dto = new UpdateLivroDto(
            "Domain Modeling",
            "Tech Books",
            3,
            "2022",
            [1],
            [10],
            [new LivroPrecoInput(100, 79.90m)]
        );

        autores.Setup(r => r.CountExistingAsync(It.IsAny<IReadOnlyCollection<int>>(), cancellationToken))
            .ReturnsAsync(1);
        assuntos.Setup(r => r.CountExistingAsync(It.IsAny<IReadOnlyCollection<int>>(), cancellationToken))
            .ReturnsAsync(1);
        canais.Setup(r => r.CountExistingAsync(It.IsAny<IReadOnlyCollection<int>>(), cancellationToken))
            .ReturnsAsync(0);

        var handler = new UpdateLivroCommandHandler(livros.Object, autores.Object, assuntos.Object, canais.Object);
        var command = new UpdateLivroCommand(10, dto);

        // Act
        var act = () => handler.Handle(command, cancellationToken);

        // Assert
        await act.Should().ThrowAsync<NotFoundException>()
            .WithMessage("Um ou mais canais de compra informados não existem.");
        livros.Verify(r => r.UpdateAsync(10, It.IsAny<UpsertLivroModel>(), cancellationToken), Times.Never);
    }
}
