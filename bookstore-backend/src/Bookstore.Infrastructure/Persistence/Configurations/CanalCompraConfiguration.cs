using Bookstore.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Bookstore.Infrastructure.Persistence.Configurations;

public sealed class CanalCompraConfiguration : IEntityTypeConfiguration<CanalCompra>
{
    public void Configure(EntityTypeBuilder<CanalCompra> builder)
    {
        builder.ToTable("Canal_Compra");
        builder.HasKey(x => x.CodCanal);

        builder.Property(x => x.CodCanal)
            .HasColumnName("CodCanal")
            .HasDefaultValueSql("SEQ_CANAL_COMPRA_CODCANAL.NEXTVAL")
            .ValueGeneratedOnAdd();
        builder.Property(x => x.Nome).HasColumnName("Nome").HasMaxLength(40).IsRequired();

        builder.HasIndex(x => x.Nome).IsUnique().HasDatabaseName("UQ_Canal_Compra_Nome");

        builder.HasMany(x => x.Precos)
            .WithOne(x => x.Canal)
            .HasForeignKey(x => x.CanalCodCanal);
    }
}
