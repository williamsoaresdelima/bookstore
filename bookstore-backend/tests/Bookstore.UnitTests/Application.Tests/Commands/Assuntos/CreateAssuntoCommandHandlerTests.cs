using Bookstore.Application.Abstractions.Repositories;
using Bookstore.Application.Assuntos;
using Bookstore.Application.Assuntos.Commands;
using FluentAssertions;
using Moq;
using Xunit;

namespace Bookstore.UnitTests.Application.Tests.Commands.Assuntos;

public sealed class CreateAssuntoCommandHandlerTests
{
    [Fact]
    public async Task Handle_Should_CreateAssunto_When_Valid()
    {
        // Arrange
        var cancellationToken = CancellationToken.None;
        var assuntos = new Mock<IAssuntoRepository>();
        var dto = new CreateAssuntoDto("Arquitetura");
        var expected = new AssuntoDto(10, dto.Descricao);

        assuntos.Setup(r => r.CreateAsync(dto.Descricao, cancellationToken)).ReturnsAsync(expected);

        var handler = new CreateAssuntoCommandHandler(assuntos.Object);
        var command = new CreateAssuntoCommand(dto);

        // Act
        var result = await handler.Handle(command, cancellationToken);

        // Assert
        result.Should().Be(expected);
        assuntos.Verify(r => r.CreateAsync(dto.Descricao, cancellationToken), Times.Once);
    }
}
