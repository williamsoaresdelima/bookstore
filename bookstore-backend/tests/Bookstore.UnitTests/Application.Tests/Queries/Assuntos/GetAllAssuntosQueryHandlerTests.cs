using Bookstore.Application.Abstractions.Repositories;
using Bookstore.Application.Assuntos;
using Bookstore.Application.Assuntos.Queries;
using Bookstore.Application.Common.Models;
using FluentAssertions;
using Moq;
using Xunit;

namespace Bookstore.UnitTests.Application.Tests.Queries.Assuntos;

public sealed class GetAllAssuntosQueryHandlerTests
{
    [Fact]
    public async Task Handle_Should_ReturnPagedResult_FromRepository()
    {
        // Arrange
        var cancellationToken = CancellationToken.None;
        var assuntos = new Mock<IAssuntoRepository>();
        var expected = new PagedResult<AssuntoDto>(
            [new AssuntoDto(1, "Arquitetura"), new AssuntoDto(2, "Design")],
            1,
            20,
            2
        );

        assuntos.Setup(r => r.GetAllAsync(1, 20, cancellationToken)).ReturnsAsync(expected);

        var handler = new GetAllAssuntosQueryHandler(assuntos.Object);
        var query = new GetAllAssuntosQuery(1, 20);

        // Act
        var result = await handler.Handle(query, cancellationToken);

        // Assert
        result.Should().Be(expected);
    }
}
