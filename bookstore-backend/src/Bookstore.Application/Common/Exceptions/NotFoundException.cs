namespace Bookstore.Application.Common.Exceptions;

public sealed class NotFoundException : Exception
{
    public NotFoundException(string message) : base(message) { }

    public static NotFoundException For<TEntity>(object key) =>
        new($"{typeof(TEntity).Name} '{key}' não encontrado.");
}
