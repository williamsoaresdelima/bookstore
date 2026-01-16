using Bookstore.Application.Abstractions.Repositories;
using Bookstore.Application.Autores;
using Bookstore.Application.Autores.Queries;
using Bookstore.Application.Common.Exceptions;
using FluentAssertions;
using Moq;
using Xunit;

namespace Bookstore.UnitTests.Application.Tests.Queries.Autores;

public sealed class GetAutorByIdQueryHandlerTests
{
    [Fact]
    public async Task Handle_Should_ReturnAutor_When_Found()
    {
        // Arrange
        var cancellationToken = CancellationToken.None;
        var autores = new Mock<IAutorRepository>();
        var expected = new AutorDto(2, "Martin Fowler");

        autores.Setup(r => r.GetByIdAsync(2, cancellationToken)).ReturnsAsync(expected);

        var handler = new GetAutorByIdQueryHandler(autores.Object);
        var query = new GetAutorByIdQuery(2);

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
        var autores = new Mock<IAutorRepository>();
        autores.Setup(r => r.GetByIdAsync(2, cancellationToken)).ReturnsAsync((AutorDto?)null);

        var handler = new GetAutorByIdQueryHandler(autores.Object);
        var query = new GetAutorByIdQuery(2);

        // Act
        var act = () => handler.Handle(query, cancellationToken);

        // Assert
        await act.Should().ThrowAsync<NotFoundException>()
            .WithMessage("Autor '2' não encontrado.");
    }
}
