using Bookstore.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Bookstore.Infrastructure.Persistence.Configurations;

public sealed class LivroConfiguration : IEntityTypeConfiguration<Livro>
{
    public void Configure(EntityTypeBuilder<Livro> builder)
    {
        builder.ToTable("Livro");
        builder.HasKey(x => x.CodL);

        builder.Property(x => x.CodL)
            .HasColumnName("CodL")
            .HasDefaultValueSql("SEQ_LIVRO_CODL.NEXTVAL")
            .ValueGeneratedOnAdd();
        builder.Property(x => x.Titulo).HasColumnName("Titulo").HasMaxLength(40).IsRequired();
        builder.Property(x => x.Editora).HasColumnName("Editora").HasMaxLength(40).IsRequired();
        builder.Property(x => x.Edicao).HasColumnName("Edicao").IsRequired();
        builder.Property(x => x.AnoPublicacao).HasColumnName("AnoPublicacao").HasMaxLength(4).IsRequired();

        builder.HasMany(x => x.Autores)
            .WithOne(x => x.Livro)
            .HasForeignKey(x => x.LivroCodL);

        builder.HasMany(x => x.Assuntos)
            .WithOne(x => x.Livro)
            .HasForeignKey(x => x.LivroCodL);

        builder.HasMany(x => x.Precos)
            .WithOne(x => x.Livro)
            .HasForeignKey(x => x.LivroCodL);
    }
}
