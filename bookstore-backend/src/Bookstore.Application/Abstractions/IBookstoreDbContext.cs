using Bookstore.Domain.Entities;
using Bookstore.Application.Reports;
using Microsoft.EntityFrameworkCore;

namespace Bookstore.Application.Abstractions;

public interface IBookstoreDbContext
{
    DbSet<Livro> Livros { get; }
    DbSet<Autor> Autores { get; }
    DbSet<Assunto> Assuntos { get; }
    DbSet<CanalCompra> CanaisCompra { get; }

    DbSet<LivroAutor> LivroAutores { get; }
    DbSet<LivroAssunto> LivroAssuntos { get; }
    DbSet<LivroPreco> LivroPrecos { get; }

    DbSet<BookReportByAuthorRow> BookReportByAuthor { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
