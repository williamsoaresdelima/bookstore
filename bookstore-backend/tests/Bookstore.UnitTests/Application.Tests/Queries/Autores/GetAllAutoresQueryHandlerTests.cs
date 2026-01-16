using Bookstore.Application.Abstractions.Repositories;
using Bookstore.Application.Autores;
using Bookstore.Application.Autores.Queries;
using Bookstore.Application.Common.Models;
using FluentAssertions;
using Moq;
using Xunit;

namespace Bookstore.UnitTests.Application.Tests.Queries.Autores;

public sealed class GetAllAutoresQueryHandlerTests
{
    [Fact]
    public async Task Handle_Should_ReturnPagedResult_FromRepository()
    {
        // Arrange
        var cancellationToken = CancellationToken.None;
        var autores = new Mock<IAutorRepository>();
        var expected = new PagedResult<AutorDto>(
            [new AutorDto(1, "Eric Evans"), new AutorDto(2, "Martin Fowler")],
            1,
            20,
            2
        );

        autores.Setup(r => r.GetAllAsync(1, 20, cancellationToken)).ReturnsAsync(expected);

        var handler = new GetAllAutoresQueryHandler(autores.Object);
        var query = new GetAllAutoresQuery(1, 20);

        // Act
        var result = await handler.Handle(query, cancellationToken);

        // Assert
        result.Should().Be(expected);
    }
}
