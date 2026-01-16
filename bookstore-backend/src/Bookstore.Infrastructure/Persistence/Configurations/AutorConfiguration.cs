using Bookstore.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Bookstore.Infrastructure.Persistence.Configurations;

public sealed class AutorConfiguration : IEntityTypeConfiguration<Autor>
{
    public void Configure(EntityTypeBuilder<Autor> builder)
    {
        builder.ToTable("Autor");
        builder.HasKey(x => x.CodAu);

        builder.Property(x => x.CodAu)
            .HasColumnName("CodAu")
            .HasDefaultValueSql("SEQ_AUTOR_CODAU.NEXTVAL")
            .ValueGeneratedOnAdd();
        builder.Property(x => x.Nome).HasColumnName("Nome").HasMaxLength(40).IsRequired();

        builder.HasMany(x => x.Livros)
            .WithOne(x => x.Autor)
            .HasForeignKey(x => x.AutorCodAu);
    }
}
