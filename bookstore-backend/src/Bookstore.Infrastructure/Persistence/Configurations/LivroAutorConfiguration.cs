using Bookstore.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Bookstore.Infrastructure.Persistence.Configurations;

public sealed class LivroAutorConfiguration : IEntityTypeConfiguration<LivroAutor>
{
    public void Configure(EntityTypeBuilder<LivroAutor> builder)
    {
        builder.ToTable("Livro_Autor");
        builder.HasKey(x => new { x.LivroCodL, x.AutorCodAu });

        builder.Property(x => x.LivroCodL).HasColumnName("Livro_CodL");
        builder.Property(x => x.AutorCodAu).HasColumnName("Autor_CodAu");

        builder.HasOne(x => x.Livro)
            .WithMany(x => x.Autores)
            .HasForeignKey(x => x.LivroCodL);

        builder.HasOne(x => x.Autor)
            .WithMany(x => x.Livros)
            .HasForeignKey(x => x.AutorCodAu);

        builder.HasIndex(x => x.LivroCodL).HasDatabaseName("IX_Livro_Autor_Livro");
        builder.HasIndex(x => x.AutorCodAu).HasDatabaseName("IX_Livro_Autor_Autor");
    }
}
