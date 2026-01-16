using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Bookstore.Infrastructure.Persistence;

public sealed class BookstoreDbContextFactory : IDesignTimeDbContextFactory<BookstoreDbContext>
{
    public BookstoreDbContext CreateDbContext(string[] args)
    {
        var connectionString =
            Environment.GetEnvironmentVariable("ConnectionStrings__Oracle");

        var optionsBuilder = new DbContextOptionsBuilder<BookstoreDbContext>();
        optionsBuilder.UseOracle(connectionString);

        return new BookstoreDbContext(optionsBuilder.Options);
    }
}
