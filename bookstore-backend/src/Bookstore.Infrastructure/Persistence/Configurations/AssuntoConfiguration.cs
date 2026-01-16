using Bookstore.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Bookstore.Infrastructure.Persistence.Configurations;

public sealed class AssuntoConfiguration : IEntityTypeConfiguration<Assunto>
{
    public void Configure(EntityTypeBuilder<Assunto> builder)
    {
        builder.ToTable("Assunto");
        builder.HasKey(x => x.CodAs);

        builder.Property(x => x.CodAs)
            .HasColumnName("codAs")
            .HasDefaultValueSql("SEQ_ASSUNTO_CODAS.NEXTVAL")
            .ValueGeneratedOnAdd();
        builder.Property(x => x.Descricao).HasColumnName("Descricao").HasMaxLength(20).IsRequired();

        builder.HasMany(x => x.Livros)
            .WithOne(x => x.Assunto)
            .HasForeignKey(x => x.AssuntoCodAs);
    }
}
