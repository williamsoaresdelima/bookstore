using Bookstore.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Bookstore.Infrastructure.Persistence.Configurations;

public sealed class LivroPrecoConfiguration : IEntityTypeConfiguration<LivroPreco>
{
    public void Configure(EntityTypeBuilder<LivroPreco> builder)
    {
        builder.ToTable("Livro_Preco");
        builder.HasKey(x => new { x.LivroCodL, x.CanalCodCanal });

        builder.Property(x => x.LivroCodL).HasColumnName("Livro_CodL");
        builder.Property(x => x.CanalCodCanal).HasColumnName("Canal_CodCanal");
        builder.Property(x => x.Preco).HasColumnName("Preco").HasPrecision(18, 2).IsRequired();

        builder.HasOne(x => x.Livro)
            .WithMany(x => x.Precos)
            .HasForeignKey(x => x.LivroCodL);

        builder.HasOne(x => x.Canal)
            .WithMany(x => x.Precos)
            .HasForeignKey(x => x.CanalCodCanal);

        builder.HasIndex(x => x.LivroCodL).HasDatabaseName("IX_Livro_Preco_Livro");
        builder.HasIndex(x => x.CanalCodCanal).HasDatabaseName("IX_Livro_Preco_Canal");
    }
}
