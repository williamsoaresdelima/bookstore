using Bookstore.Application.Abstractions.Repositories;
using Bookstore.Application.CanaisCompra;
using Bookstore.Application.CanaisCompra.Queries;
using Bookstore.Application.Common.Exceptions;
using FluentAssertions;
using Moq;
using Xunit;

namespace Bookstore.UnitTests.Application.Tests.Queries.CanaisCompra;

public sealed class GetCanalCompraByIdQueryHandlerTests
{
    [Fact]
    public async Task Handle_Should_ReturnCanal_When_Found()
    {
        // Arrange
        var cancellationToken = CancellationToken.None;
        var canais = new Mock<ICanalCompraRepository>();
        var expected = new CanalCompraDto(3, "Online");

        canais.Setup(r => r.GetByIdAsync(3, cancellationToken)).ReturnsAsync(expected);

        var handler = new GetCanalCompraByIdQueryHandler(canais.Object);
        var query = new GetCanalCompraByIdQuery(3);

        // Act
        var result = await handler.Handle(query, cancellationToken);

        // Assert
        result.Should().Be(expected);
    }

    [Fact]
    public async Task Handle_Should_ThrowNotFound_When_NotFound()
    {
        // Arrange
        var cancellationToken = CancellationToken.None;
        var canais = new Mock<ICanalCompraRepository>();
        canais.Setup(r => r.GetByIdAsync(3, cancellationToken)).ReturnsAsync((CanalCompraDto?)null);

        var handler = new GetCanalCompraByIdQueryHandler(canais.Object);
        var query = new GetCanalCompraByIdQuery(3);

        // Act
        var act = () => handler.Handle(query, cancellationToken);

        // Assert
        await act.Should().ThrowAsync<NotFoundException>()
            .WithMessage("CanalCompra '3' não encontrado.");
    }
}
