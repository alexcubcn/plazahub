using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ParkingHub.Domain.Spots;

namespace ParkingHub.Infrastructure.Persistence.Configurations;

public class AnuncioVentaConfiguration : IEntityTypeConfiguration<AnuncioVenta>
{
    public void Configure(EntityTypeBuilder<AnuncioVenta> builder)
    {
        builder.ToTable("AnunciosVenta");
        builder.HasKey(x => x.Id);

        builder.Property(x => x.VisibilidadPrecio).IsRequired().HasMaxLength(20);
        builder.Property(x => x.Estado).IsRequired().HasMaxLength(20);
        builder.Property(x => x.DescripcionVenta).HasMaxLength(2000);
        builder.Property(x => x.PrecioVenta).HasPrecision(12, 2);

        // Un solo anuncio ACTIVO por plaza
        builder.HasIndex(x => x.PlazaId)
            .IsUnique()
            .HasFilter("\"Estado\" = 'ACTIVO'")
            .HasDatabaseName("IX_AnunciosVenta_PlazaId_Activo");
    }
}
