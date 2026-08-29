using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ParkingHub.Domain.Community;
using ParkingHub.Infrastructure.Auth;

namespace ParkingHub.Infrastructure.Persistence.Configurations;

public class GastoComunidadConfiguration : IEntityTypeConfiguration<GastoComunidad>
{
    public void Configure(EntityTypeBuilder<GastoComunidad> builder)
    {
        builder.ToTable("GastoComunidad");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Importe).HasPrecision(18, 2).IsRequired();
        builder.Property(x => x.Descripcion).IsRequired().HasMaxLength(500);
        builder.Property(x => x.Proveedor).HasMaxLength(200);
        builder.Property(x => x.DocumentoUrl).HasMaxLength(2000);
        builder.Property(x => x.CreadoPorId).HasMaxLength(450);

        builder.HasIndex(x => x.ParkingId).HasDatabaseName("IX_GastoComunidad_ParkingId");
        builder.HasIndex(x => x.CategoriaId).HasDatabaseName("IX_GastoComunidad_CategoriaId");

        builder.HasOne(x => x.Categoria)
            .WithMany()
            .HasForeignKey(x => x.CategoriaId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<ParkingHub.Domain.Parkings.Parking>()
            .WithMany()
            .HasForeignKey(x => x.ParkingId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne<ApplicationUser>()
            .WithMany()
            .HasForeignKey(x => x.CreadoPorId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
