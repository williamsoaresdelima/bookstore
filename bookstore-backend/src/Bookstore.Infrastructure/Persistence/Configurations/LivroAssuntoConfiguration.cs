using Bookstore.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Bookstore.Infrastructure.Persistence.Configurations;

public sealed class LivroAssuntoConfiguration : IEntityTypeConfiguration<LivroAssunto>
{
    public void Configure(EntityTypeBuilder<LivroAssunto> builder)
    {
        builder.ToTable("Livro_Assunto");
        builder.HasKey(x => new { x.LivroCodL, x.AssuntoCodAs });

        builder.Property(x => x.LivroCodL).HasColumnName("Livro_CodL");
        builder.Property(x => x.AssuntoCodAs).HasColumnName("Assunto_codAs");

        builder.HasOne(x => x.Livro)
            .WithMany(x => x.Assuntos)
            .HasForeignKey(x => x.LivroCodL);

        builder.HasOne(x => x.Assunto)
            .WithMany(x => x.Livros)
            .HasForeignKey(x => x.AssuntoCodAs);

        builder.HasIndex(x => x.LivroCodL).HasDatabaseName("IX_Livro_Assunto_Livro");
        builder.HasIndex(x => x.AssuntoCodAs).HasDatabaseName("IX_Livro_Assunto_Assunto");
    }
}
