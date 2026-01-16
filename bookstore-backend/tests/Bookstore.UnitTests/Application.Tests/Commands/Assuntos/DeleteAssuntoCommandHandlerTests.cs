using Bookstore.Application.Abstractions.Repositories;
using Bookstore.Application.Assuntos.Commands;
using Bookstore.Application.Common.Exceptions;
using FluentAssertions;
using Moq;
using Xunit;

namespace Bookstore.UnitTests.Application.Tests.Commands.Assuntos;

public sealed class DeleteAssuntoCommandHandlerTests
{
    [Fact]
    public async Task Handle_Should_DeleteAssunto_When_RepositoryDeletes()
    {
        // Arrange
        var cancellationToken = CancellationToken.None;
        var assuntos = new Mock<IAssuntoRepository>();
        assuntos.Setup(r => r.DeleteAsync(3, cancellationToken)).ReturnsAsync(true);

        var handler = new DeleteAssuntoCommandHandler(assuntos.Object);
        var command = new DeleteAssuntoCommand(3);

        // Act
        await handler.Handle(command, cancellationToken);

        // Assert
        assuntos.Verify(r => r.DeleteAsync(3, cancellationToken), Times.Once);
    }

    [Fact]
    public async Task Handle_Should_ThrowNotFound_When_AssuntoDoesNotExist()
    {
        // Arrange
        var cancellationToken = CancellationToken.None;
        var assuntos = new Mock<IAssuntoRepository>();
        assuntos.Setup(r => r.DeleteAsync(3, cancellationToken)).ReturnsAsync(false);

        var handler = new DeleteAssuntoCommandHandler(assuntos.Object);
        var command = new DeleteAssuntoCommand(3);

        // Act
        var act = () => handler.Handle(command, cancellationToken);

        // Assert
        await act.Should().ThrowAsync<NotFoundException>()
            .WithMessage("Assunto '3' não encontrado.");
    }
}
