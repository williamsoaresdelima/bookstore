using Bookstore.Application.Abstractions.Repositories;
using Bookstore.Application.CanaisCompra;
using Bookstore.Application.CanaisCompra.Commands;
using Bookstore.Application.Common.Exceptions;
using FluentAssertions;
using Moq;
using Xunit;

namespace Bookstore.UnitTests.Application.Tests.Commands.CanaisCompra;

public sealed class CreateCanalCompraCommandHandlerTests
{
    [Fact]
    public async Task Handle_Should_CreateCanal_When_NameIsUnique()
    {
        // Arrange
        var cancellationToken = CancellationToken.None;
        var canais = new Mock<ICanalCompraRepository>();
        var dto = new CreateCanalCompraDto("  Online  ");
        var expected = new CanalCompraDto(3, "Online");

        canais.Setup(r => r.NameExistsAsync("Online", null, cancellationToken)).ReturnsAsync(false);
        canais.Setup(r => r.CreateAsync("Online", cancellationToken)).ReturnsAsync(expected);

        var handler = new CreateCanalCompraCommandHandler(canais.Object);
        var command = new CreateCanalCompraCommand(dto);

        // Act
        var result = await handler.Handle(command, cancellationToken);

        // Assert
        result.Should().Be(expected);
        canais.Verify(r => r.CreateAsync("Online", cancellationToken), Times.Once);
    }

    [Fact]
    public async Task Handle_Should_ThrowConflict_When_NameExists()
    {
        // Arrange
        var cancellationToken = CancellationToken.None;
        var canais = new Mock<ICanalCompraRepository>();
        var dto = new CreateCanalCompraDto("Online");

        canais.Setup(r => r.NameExistsAsync("Online", null, cancellationToken)).ReturnsAsync(true);

        var handler = new CreateCanalCompraCommandHandler(canais.Object);
        var command = new CreateCanalCompraCommand(dto);

        // Act
        var act = () => handler.Handle(command, cancellationToken);

        // Assert
        await act.Should().ThrowAsync<ConflictException>()
            .WithMessage("CanalCompra com nome 'Online' já existe.");
        canais.Verify(r => r.CreateAsync(It.IsAny<string>(), cancellationToken), Times.Never);
    }
}
