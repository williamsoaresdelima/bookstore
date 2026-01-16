using Bookstore.Application.Abstractions.Repositories;
using Bookstore.Application.CanaisCompra;
using Bookstore.Application.CanaisCompra.Commands;
using Bookstore.Application.Common.Exceptions;
using FluentAssertions;
using Moq;
using Xunit;

namespace Bookstore.UnitTests.Application.Tests.Commands.CanaisCompra;

public sealed class UpdateCanalCompraCommandHandlerTests
{
    [Fact]
    public async Task Handle_Should_UpdateCanal_When_NameIsUnique()
    {
        // Arrange
        var cancellationToken = CancellationToken.None;
        var canais = new Mock<ICanalCompraRepository>();
        var dto = new UpdateCanalCompraDto("  Online  ");
        var expected = new CanalCompraDto(3, "Online");

        canais.Setup(r => r.NameExistsAsync("Online", 3, cancellationToken)).ReturnsAsync(false);
        canais.Setup(r => r.UpdateAsync(3, "Online", cancellationToken)).ReturnsAsync(expected);

        var handler = new UpdateCanalCompraCommandHandler(canais.Object);
        var command = new UpdateCanalCompraCommand(3, dto);

        // Act
        var result = await handler.Handle(command, cancellationToken);

        // Assert
        result.Should().Be(expected);
        canais.Verify(r => r.UpdateAsync(3, "Online", cancellationToken), Times.Once);
    }

    [Fact]
    public async Task Handle_Should_ThrowConflict_When_NameExists()
    {
        // Arrange
        var cancellationToken = CancellationToken.None;
        var canais = new Mock<ICanalCompraRepository>();
        var dto = new UpdateCanalCompraDto("Online");

        canais.Setup(r => r.NameExistsAsync("Online", 3, cancellationToken)).ReturnsAsync(true);

        var handler = new UpdateCanalCompraCommandHandler(canais.Object);
        var command = new UpdateCanalCompraCommand(3, dto);

        // Act
        var act = () => handler.Handle(command, cancellationToken);

        // Assert
        await act.Should().ThrowAsync<ConflictException>()
            .WithMessage("CanalCompra com nome 'Online' já existe.");
        canais.Verify(r => r.UpdateAsync(It.IsAny<int>(), It.IsAny<string>(), cancellationToken), Times.Never);
    }

    [Fact]
    public async Task Handle_Should_ThrowNotFound_When_CanalDoesNotExist()
    {
        // Arrange
        var cancellationToken = CancellationToken.None;
        var canais = new Mock<ICanalCompraRepository>();
        var dto = new UpdateCanalCompraDto("Online");

        canais.Setup(r => r.NameExistsAsync("Online", 3, cancellationToken)).ReturnsAsync(false);
        canais.Setup(r => r.UpdateAsync(3, "Online", cancellationToken)).ReturnsAsync((CanalCompraDto?)null);

        var handler = new UpdateCanalCompraCommandHandler(canais.Object);
        var command = new UpdateCanalCompraCommand(3, dto);

        // Act
        var act = () => handler.Handle(command, cancellationToken);

        // Assert
        await act.Should().ThrowAsync<NotFoundException>()
            .WithMessage("CanalCompra '3' não encontrado.");
    }
}
