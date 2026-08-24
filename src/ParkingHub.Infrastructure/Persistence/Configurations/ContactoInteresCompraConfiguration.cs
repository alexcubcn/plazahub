using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ParkingHub.Domain.Spots;

namespace ParkingHub.Infrastructure.Persistence.Configurations;

public class ContactoInteresCompraConfiguration : IEntityTypeConfiguration<ContactoInteresCompra>
{
    public void Configure(EntityTypeBuilder<ContactoInteresCompra> builder)
    {
        builder.ToTable("ContactosInteresCompra");
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Nombre).IsRequired().HasMaxLength(200);
        builder.Property(x => x.Email).IsRequired().HasMaxLength(256);
        builder.Property(x => x.Telefono).IsRequired().HasMaxLength(30);
        builder.Property(x => x.Mensaje).HasMaxLength(500);
        builder.Property(x => x.Estado).IsRequired().HasMaxLength(20);

        builder.HasIndex(x => new { x.AnuncioVentaId, x.Estado })
            .HasDatabaseName("IX_ContactosInteresCompra_AnuncioVentaId_Estado");

        builder.HasOne(x => x.Anuncio)
            .WithMany()
            .HasForeignKey(x => x.AnuncioVentaId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
