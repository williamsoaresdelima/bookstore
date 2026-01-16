using Bookstore.Application.Abstractions.Repositories;
using Bookstore.Application.Autores;
using Bookstore.Application.Autores.Commands;
using Bookstore.Application.Common.Exceptions;
using FluentAssertions;
using Moq;
using Xunit;

namespace Bookstore.UnitTests.Application.Tests.Commands.Autores;

public sealed class UpdateAutorCommandHandlerTests
{
    [Fact]
    public async Task Handle_Should_UpdateAutor_When_Found()
    {
        // Arrange
        var cancellationToken = CancellationToken.None;
        var autores = new Mock<IAutorRepository>();
        var dto = new UpdateAutorDto("Eric Evans");
        var expected = new AutorDto(5, dto.Nome);

        autores.Setup(r => r.UpdateAsync(5, dto.Nome, cancellationToken)).ReturnsAsync(expected);

        var handler = new UpdateAutorCommandHandler(autores.Object);
        var command = new UpdateAutorCommand(5, dto);

        // Act
        var result = await handler.Handle(command, cancellationToken);

        // Assert
        result.Should().Be(expected);
    }

    [Fact]
    public async Task Handle_Should_ThrowNotFound_When_AutorDoesNotExist()
    {
        // Arrange
        var cancellationToken = CancellationToken.None;
        var autores = new Mock<IAutorRepository>();
        var dto = new UpdateAutorDto("Eric Evans");

        autores.Setup(r => r.UpdateAsync(5, dto.Nome, cancellationToken)).ReturnsAsync((AutorDto?)null);

        var handler = new UpdateAutorCommandHandler(autores.Object);
        var command = new UpdateAutorCommand(5, dto);

        // Act
        var act = () => handler.Handle(command, cancellationToken);

        // Assert
        await act.Should().ThrowAsync<NotFoundException>()
            .WithMessage("Autor '5' não encontrado.");
    }
}
