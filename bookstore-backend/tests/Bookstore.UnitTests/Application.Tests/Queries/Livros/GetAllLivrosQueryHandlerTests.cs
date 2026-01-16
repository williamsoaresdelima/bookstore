using Bookstore.Application.Abstractions.Repositories;
using Bookstore.Application.Common.Models;
using Bookstore.Application.Livros;
using Bookstore.Application.Livros.Queries;
using FluentAssertions;
using Moq;
using Xunit;

namespace Bookstore.UnitTests.Application.Tests.Queries.Livros;

public sealed class GetAllLivrosQueryHandlerTests
{
    [Fact]
    public async Task Handle_Should_ReturnPagedResult_FromRepository()
    {
        // Arrange
        var cancellationToken = CancellationToken.None;
        var livros = new Mock<ILivroRepository>();
        var expected = new PagedResult<LivroListItemDto>(
            [
                new LivroListItemDto(1, "Clean Code", "Tech", 1, "2010"),
                new LivroListItemDto(2, "DDD", "Tech", 2, "2015")
            ],
            1,
            20,
            2
        );

        livros.Setup(r => r.GetAllAsync(1, 20, cancellationToken)).ReturnsAsync(expected);

        var handler = new GetAllLivrosQueryHandler(livros.Object);
        var query = new GetAllLivrosQuery(1, 20);

        // Act
        var result = await handler.Handle(query, cancellationToken);

        // Assert
        result.Should().Be(expected);
    }
}
