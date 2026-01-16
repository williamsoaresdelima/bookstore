using Bookstore.Application.Abstractions;
using Bookstore.Application.Abstractions.Repositories;
using Bookstore.Infrastructure.Persistence;
using Bookstore.Infrastructure.Persistence.Repositories;
using Bookstore.Infrastructure.Persistence.Seeding;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Bookstore.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Oracle")
            ?? throw new InvalidOperationException("Connection string 'Oracle' não configurada.");

        services.AddDbContext<BookstoreDbContext>(options => options.UseOracle(connectionString));

        services.AddScoped<IBookstoreDbContext>(sp => sp.GetRequiredService<BookstoreDbContext>());
        services.AddScoped<IDatabaseInitializer, DatabaseInitializer>();

        services.AddScoped<IDbSeeder, CanalCompraSeeder>();
        services.AddScoped<IDbSeeder, AutorSeeder>();
        services.AddScoped<IDbSeeder, AssuntoSeeder>();
        services.AddScoped<IDbSeeder, LivroSeeder>();
        services.AddScoped<IDbSeeder, LivroRelacionamentosEPrecosSeeder>();

        services.AddScoped<IAssuntoRepository, AssuntoRepository>();
        services.AddScoped<IAutorRepository, AutorRepository>();
        services.AddScoped<ICanalCompraRepository, CanalCompraRepository>();
        services.AddScoped<ILivroRepository, LivroRepository>();

        return services;
    }
}
