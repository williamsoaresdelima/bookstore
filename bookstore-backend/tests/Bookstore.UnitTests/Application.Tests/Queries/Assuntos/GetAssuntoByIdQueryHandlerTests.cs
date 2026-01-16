using Bookstore.Application.Abstractions.Repositories;
using Bookstore.Application.Assuntos;
using Bookstore.Application.Assuntos.Queries;
using Bookstore.Application.Common.Exceptions;
using FluentAssertions;
using Moq;
using Xunit;

namespace Bookstore.UnitTests.Application.Tests.Queries.Assuntos;

public sealed class GetAssuntoByIdQueryHandlerTests
{
    [Fact]
    public async Task Handle_Should_ReturnAssunto_When_Found()
    {
        // Arrange
        var cancellationToken = CancellationToken.None;
        var assuntos = new Mock<IAssuntoRepository>();
        var expected = new AssuntoDto(3, "Arquitetura");

        assuntos.Setup(r => r.GetByIdAsync(3, cancellationToken)).ReturnsAsync(expected);

        var handler = new GetAssuntoByIdQueryHandler(assuntos.Object);
        var query = new GetAssuntoByIdQuery(3);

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
        var assuntos = new Mock<IAssuntoRepository>();
        assuntos.Setup(r => r.GetByIdAsync(3, cancellationToken)).ReturnsAsync((AssuntoDto?)null);

        var handler = new GetAssuntoByIdQueryHandler(assuntos.Object);
        var query = new GetAssuntoByIdQuery(3);

        // Act
        var act = () => handler.Handle(query, cancellationToken);

        // Assert
        await act.Should().ThrowAsync<NotFoundException>()
            .WithMessage("Assunto '3' não encontrado.");
    }
}
