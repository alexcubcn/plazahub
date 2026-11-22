using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ParkingHub.Domain.Garita;
using ParkingHub.Domain.Parkings;

namespace ParkingHub.Infrastructure.Persistence.Configurations;

public class DiaGaritaConfiguration : IEntityTypeConfiguration<DiaGarita>
{
    public void Configure(EntityTypeBuilder<DiaGarita> builder)
    {
        builder.ToTable("dias_garita");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.CreadoPorId).IsRequired().HasMaxLength(450);
        builder.Property(x => x.CreadoEn).IsRequired();

        builder.HasOne<Parking>()
            .WithMany()
            .HasForeignKey(x => x.ParkingId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(x => x.Franjas)
            .WithOne(x => x.DiaGarita)
            .HasForeignKey(x => x.DiaGaritaId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(x => new { x.ParkingId, x.Fecha }).IsUnique();
        builder.HasIndex(x => x.ParkingId);
    }
}
