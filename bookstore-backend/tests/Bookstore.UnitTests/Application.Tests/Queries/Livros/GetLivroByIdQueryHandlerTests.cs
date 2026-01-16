using Bookstore.Application.Abstractions.Repositories;
using Bookstore.Application.Common.Exceptions;
using Bookstore.Application.Livros;
using Bookstore.Application.Livros.Queries;
using FluentAssertions;
using Moq;
using Xunit;

namespace Bookstore.UnitTests.Application.Tests.Queries.Livros;

public sealed class GetLivroByIdQueryHandlerTests
{
    [Fact]
    public async Task Handle_Should_ReturnLivro_When_Found()
    {
        // Arrange
        var cancellationToken = CancellationToken.None;
        var livros = new Mock<ILivroRepository>();
        var expected = new LivroDto(
            10,
            "DDD",
            "Tech",
            1,
            "2020",
            [new LivroAutorDto(1, "Autor")],
            [new LivroAssuntoDto(2, "Assunto")],
            [new LivroPrecoDto(3, "Online", 39.90m)]
        );

        livros.Setup(r => r.GetByIdAsync(10, cancellationToken)).ReturnsAsync(expected);

        var handler = new GetLivroByIdQueryHandler(livros.Object);
        var query = new GetLivroByIdQuery(10);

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
        var livros = new Mock<ILivroRepository>();
        livros.Setup(r => r.GetByIdAsync(10, cancellationToken)).ReturnsAsync((LivroDto?)null);

        var handler = new GetLivroByIdQueryHandler(livros.Object);
        var query = new GetLivroByIdQuery(10);

        // Act
        var act = () => handler.Handle(query, cancellationToken);

        // Assert
        await act.Should().ThrowAsync<NotFoundException>()
            .WithMessage("Livro '10' não encontrado.");
    }
}
