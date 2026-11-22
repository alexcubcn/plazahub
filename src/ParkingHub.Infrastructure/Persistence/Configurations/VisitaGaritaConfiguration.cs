using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ParkingHub.Domain.Garita;
using ParkingHub.Domain.Parkings;

namespace ParkingHub.Infrastructure.Persistence.Configurations;

public class VisitaGaritaConfiguration : IEntityTypeConfiguration<VisitaGarita>
{
    public void Configure(EntityTypeBuilder<VisitaGarita> builder)
    {
        builder.ToTable("visitas_garita");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.InquilinoId).IsRequired().HasMaxLength(450);
        builder.Property(x => x.Estado).IsRequired().HasMaxLength(20);
        builder.Property(x => x.Nota).HasMaxLength(500);
        builder.Property(x => x.CreadaEn).IsRequired();

        builder.HasOne<Parking>()
            .WithMany()
            .HasForeignKey(x => x.ParkingId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(x => new { x.ParkingId, x.Estado });
        builder.HasIndex(x => new { x.FranjaGaritaId, x.InquilinoId });
    }
}
