using Bookstore.Application.Abstractions;
using Bookstore.Application.Reports;
using Bookstore.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Bookstore.Infrastructure.Persistence;

public sealed class BookstoreDbContext(DbContextOptions<BookstoreDbContext> options)
    : DbContext(options), IBookstoreDbContext
{
    public DbSet<Livro> Livros => Set<Livro>();
    public DbSet<Autor> Autores => Set<Autor>();
    public DbSet<Assunto> Assuntos => Set<Assunto>();
    public DbSet<CanalCompra> CanaisCompra => Set<CanalCompra>();

    public DbSet<LivroAutor> LivroAutores => Set<LivroAutor>();
    public DbSet<LivroAssunto> LivroAssuntos => Set<LivroAssunto>();
    public DbSet<LivroPreco> LivroPrecos => Set<LivroPreco>();

    public DbSet<BookReportByAuthorRow> BookReportByAuthor => Set<BookReportByAuthorRow>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(BookstoreDbContext).Assembly);

        modelBuilder.Entity<BookReportByAuthorRow>(eb =>
        {
            eb.HasNoKey();
            eb.ToView("VW_BOOKREPORTBYAUTHOR");

            eb.Property(x => x.AutorId).HasColumnName("AUTORID");
            eb.Property(x => x.AutorNome).HasColumnName("AUTORNOME").HasMaxLength(40);

            eb.Property(x => x.LivroId).HasColumnName("LIVROID");
            eb.Property(x => x.LivroTitulo).HasColumnName("LIVROTITULO").HasMaxLength(40);
            eb.Property(x => x.LivroEditora).HasColumnName("LIVROEDITORA").HasMaxLength(40);
            eb.Property(x => x.LivroEdicao).HasColumnName("LIVROEDICAO");
            eb.Property(x => x.LivroAnoPublicacao).HasColumnName("LIVROANOPUBLICACAO").HasMaxLength(4);

            eb.Property(x => x.AssuntoId).HasColumnName("ASSUNTOID");
            eb.Property(x => x.AssuntoDescricao).HasColumnName("ASSUNTODESCRICAO").HasMaxLength(20);
        });

        base.OnModelCreating(modelBuilder);
    }
}
