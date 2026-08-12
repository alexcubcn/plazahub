using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PlazaHub.Domain.Parkings;

namespace PlazaHub.Infrastructure.Persistence.Configurations;

public class ParkingConfiguration : IEntityTypeConfiguration<Parking>
{
    public void Configure(EntityTypeBuilder<Parking> builder)
    {
        builder.ToTable("Parkings");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Slug).IsRequired().HasMaxLength(100);
        builder.HasIndex(x => x.Slug).IsUnique();
        builder.Property(x => x.Plan).IsRequired().HasMaxLength(20);
        builder.Property(x => x.AdminId).IsRequired().HasMaxLength(450);
        builder.Property(x => x.DominioCustom).HasMaxLength(255);
    }
}
