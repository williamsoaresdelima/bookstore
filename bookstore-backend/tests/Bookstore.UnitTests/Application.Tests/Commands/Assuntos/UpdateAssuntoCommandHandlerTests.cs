using Bookstore.Application.Abstractions.Repositories;
using Bookstore.Application.Assuntos;
using Bookstore.Application.Assuntos.Commands;
using Bookstore.Application.Common.Exceptions;
using FluentAssertions;
using Moq;
using Xunit;

namespace Bookstore.UnitTests.Application.Tests.Commands.Assuntos;

public sealed class UpdateAssuntoCommandHandlerTests
{
    [Fact]
    public async Task Handle_Should_UpdateAssunto_When_Found()
    {
        // Arrange
        var cancellationToken = CancellationToken.None;
        var assuntos = new Mock<IAssuntoRepository>();
        var dto = new UpdateAssuntoDto("Arquitetura");
        var expected = new AssuntoDto(3, dto.Descricao);

        assuntos.Setup(r => r.UpdateAsync(3, dto.Descricao, cancellationToken)).ReturnsAsync(expected);

        var handler = new UpdateAssuntoCommandHandler(assuntos.Object);
        var command = new UpdateAssuntoCommand(3, dto);

        // Act
        var result = await handler.Handle(command, cancellationToken);

        // Assert
        result.Should().Be(expected);
    }

    [Fact]
    public async Task Handle_Should_ThrowNotFound_When_AssuntoDoesNotExist()
    {
        // Arrange
        var cancellationToken = CancellationToken.None;
        var assuntos = new Mock<IAssuntoRepository>();
        var dto = new UpdateAssuntoDto("Arquitetura");

        assuntos.Setup(r => r.UpdateAsync(3, dto.Descricao, cancellationToken)).ReturnsAsync((AssuntoDto?)null);

        var handler = new UpdateAssuntoCommandHandler(assuntos.Object);
        var command = new UpdateAssuntoCommand(3, dto);

        // Act
        var act = () => handler.Handle(command, cancellationToken);

        // Assert
        await act.Should().ThrowAsync<NotFoundException>()
            .WithMessage("Assunto '3' não encontrado.");
    }
}
