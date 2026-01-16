namespace Bookstore.Application.Abstractions;

public interface IDbSeeder
{
    int Order { get; }
    Task SeedAsync(CancellationToken cancellationToken = default);
}
