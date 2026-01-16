using Bookstore.Application.Abstractions.Repositories;
using Bookstore.Application.Common.Exceptions;
using Bookstore.Application.Livros.Commands;
using FluentAssertions;
using Moq;
using Xunit;

namespace Bookstore.UnitTests.Application.Tests.Commands.Livros;

public sealed class DeleteLivroCommandHandlerTests
{
    [Fact]
    public async Task Handle_Should_DeleteLivro_When_RepositoryDeletes()
    {
        // Arrange
        var cancellationToken = CancellationToken.None;
        var livros = new Mock<ILivroRepository>();
        livros.Setup(r => r.DeleteAsync(10, cancellationToken)).ReturnsAsync(true);

        var handler = new DeleteLivroCommandHandler(livros.Object);
        var command = new DeleteLivroCommand(10);

        // Act
        await handler.Handle(command, cancellationToken);

        // Assert
        livros.Verify(r => r.DeleteAsync(10, cancellationToken), Times.Once);
    }

    [Fact]
    public async Task Handle_Should_ThrowNotFound_When_LivroDoesNotExist()
    {
        // Arrange
        var cancellationToken = CancellationToken.None;
        var livros = new Mock<ILivroRepository>();
        livros.Setup(r => r.DeleteAsync(10, cancellationToken)).ReturnsAsync(false);

        var handler = new DeleteLivroCommandHandler(livros.Object);
        var command = new DeleteLivroCommand(10);

        // Act
        var act = () => handler.Handle(command, cancellationToken);

        // Assert
        await act.Should().ThrowAsync<NotFoundException>()
            .WithMessage("Livro '10' não encontrado.");
    }
}
