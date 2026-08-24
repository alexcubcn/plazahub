using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ParkingHub.Domain.Community;

namespace ParkingHub.Infrastructure.Persistence.Configurations;

public class ConceptoComunidadConfiguration : IEntityTypeConfiguration<ConceptoComunidad>
{
    public void Configure(EntityTypeBuilder<ConceptoComunidad> builder)
    {
        builder.ToTable("ConceptosComunidad");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Titulo).IsRequired().HasMaxLength(200);
        builder.Property(x => x.Descripcion).HasMaxLength(1000);
        builder.Property(x => x.Tipo).IsRequired().HasMaxLength(20);
        builder.Property(x => x.Periodicidad).HasMaxLength(20);
        builder.Property(x => x.Importe).HasPrecision(18, 2);
        builder.Property(x => x.Estado).IsRequired().HasMaxLength(20);

        builder.HasIndex(x => x.ParkingId).HasDatabaseName("IX_ConceptosComunidad_ParkingId");

        builder.HasOne<ParkingHub.Domain.Parkings.Parking>()
            .WithMany()
            .HasForeignKey(x => x.ParkingId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
