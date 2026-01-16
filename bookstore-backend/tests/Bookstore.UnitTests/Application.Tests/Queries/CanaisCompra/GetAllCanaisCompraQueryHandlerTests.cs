using Bookstore.Application.Abstractions.Repositories;
using Bookstore.Application.CanaisCompra;
using Bookstore.Application.CanaisCompra.Queries;
using Bookstore.Application.Common.Models;
using FluentAssertions;
using Moq;
using Xunit;

namespace Bookstore.UnitTests.Application.Tests.Queries.CanaisCompra;

public sealed class GetAllCanaisCompraQueryHandlerTests
{
    [Fact]
    public async Task Handle_Should_ReturnPagedResult_FromRepository()
    {
        // Arrange
        var cancellationToken = CancellationToken.None;
        var canais = new Mock<ICanalCompraRepository>();
        var expected = new PagedResult<CanalCompraDto>(
            [new CanalCompraDto(1, "Online"), new CanalCompraDto(2, "Loja")],
            1,
            20,
            2
        );

        canais.Setup(r => r.GetAllAsync(1, 20, cancellationToken)).ReturnsAsync(expected);

        var handler = new GetAllCanaisCompraQueryHandler(canais.Object);
        var query = new GetAllCanaisCompraQuery(1, 20);

        // Act
        var result = await handler.Handle(query, cancellationToken);

        // Assert
        result.Should().Be(expected);
    }
}
