using Bookstore.Application.Abstractions.Repositories;
using Bookstore.Application.Autores.Commands;
using Bookstore.Application.Common.Exceptions;
using FluentAssertions;
using Moq;
using Xunit;

namespace Bookstore.UnitTests.Application.Tests.Commands.Autores;

public sealed class DeleteAutorCommandHandlerTests
{
    [Fact]
    public async Task Handle_Should_DeleteAutor_When_RepositoryDeletes()
    {
        // Arrange
        var cancellationToken = CancellationToken.None;
        var autores = new Mock<IAutorRepository>();
        autores.Setup(r => r.DeleteAsync(5, cancellationToken)).ReturnsAsync(true);

        var handler = new DeleteAutorCommandHandler(autores.Object);
        var command = new DeleteAutorCommand(5);

        // Act
        await handler.Handle(command, cancellationToken);

        // Assert
        autores.Verify(r => r.DeleteAsync(5, cancellationToken), Times.Once);
    }

    [Fact]
    public async Task Handle_Should_ThrowNotFound_When_AutorDoesNotExist()
    {
        // Arrange
        var cancellationToken = CancellationToken.None;
        var autores = new Mock<IAutorRepository>();
        autores.Setup(r => r.DeleteAsync(5, cancellationToken)).ReturnsAsync(false);

        var handler = new DeleteAutorCommandHandler(autores.Object);
        var command = new DeleteAutorCommand(5);

        // Act
        var act = () => handler.Handle(command, cancellationToken);

        // Assert
        await act.Should().ThrowAsync<NotFoundException>()
            .WithMessage("Autor '5' não encontrado.");
    }
}
