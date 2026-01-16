using Bookstore.Application.Abstractions.Repositories;
using Bookstore.Application.CanaisCompra.Commands;
using Bookstore.Application.Common.Exceptions;
using FluentAssertions;
using Moq;
using Xunit;

namespace Bookstore.UnitTests.Application.Tests.Commands.CanaisCompra;

public sealed class DeleteCanalCompraCommandHandlerTests
{
    [Fact]
    public async Task Handle_Should_DeleteCanal_When_RepositoryDeletes()
    {
        // Arrange
        var cancellationToken = CancellationToken.None;
        var canais = new Mock<ICanalCompraRepository>();
        canais.Setup(r => r.DeleteAsync(3, cancellationToken)).ReturnsAsync(true);

        var handler = new DeleteCanalCompraCommandHandler(canais.Object);
        var command = new DeleteCanalCompraCommand(3);

        // Act
        await handler.Handle(command, cancellationToken);

        // Assert
        canais.Verify(r => r.DeleteAsync(3, cancellationToken), Times.Once);
    }

    [Fact]
    public async Task Handle_Should_ThrowNotFound_When_CanalDoesNotExist()
    {
        // Arrange
        var cancellationToken = CancellationToken.None;
        var canais = new Mock<ICanalCompraRepository>();
        canais.Setup(r => r.DeleteAsync(3, cancellationToken)).ReturnsAsync(false);

        var handler = new DeleteCanalCompraCommandHandler(canais.Object);
        var command = new DeleteCanalCompraCommand(3);

        // Act
        var act = () => handler.Handle(command, cancellationToken);

        // Assert
        await act.Should().ThrowAsync<NotFoundException>()
            .WithMessage("CanalCompra '3' não encontrado.");
    }
}
