using Bookstore.Application.Abstractions.Repositories;
using Bookstore.Application.Autores;
using Bookstore.Application.Autores.Commands;
using FluentAssertions;
using Moq;
using Xunit;

namespace Bookstore.UnitTests.Application.Tests.Commands.Autores;

public sealed class CreateAutorCommandHandlerTests
{
    [Fact]
    public async Task Handle_Should_CreateAutor_When_Valid()
    {
        // Arrange
        var cancellationToken = CancellationToken.None;
        var autores = new Mock<IAutorRepository>();
        var dto = new CreateAutorDto("Martin Fowler");
        var expected = new AutorDto(10, dto.Nome);

        autores.Setup(r => r.CreateAsync(dto.Nome, cancellationToken)).ReturnsAsync(expected);

        var handler = new CreateAutorCommandHandler(autores.Object);
        var command = new CreateAutorCommand(dto);

        // Act
        var result = await handler.Handle(command, cancellationToken);

        // Assert
        result.Should().Be(expected);
        autores.Verify(r => r.CreateAsync(dto.Nome, cancellationToken), Times.Once);
    }
}
