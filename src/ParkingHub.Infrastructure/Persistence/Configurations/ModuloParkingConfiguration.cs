using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ParkingHub.Domain.Parkings;

namespace ParkingHub.Infrastructure.Persistence.Configurations;

public class ModuloParkingConfiguration : IEntityTypeConfiguration<ModuloParking>
{
    public void Configure(EntityTypeBuilder<ModuloParking> builder)
    {
        builder.ToTable("ModulosParking");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Modulo).IsRequired().HasMaxLength(50);
        builder.HasIndex(x => new { x.ParkingId, x.Modulo }).IsUnique();
        builder.HasOne<Parking>()
            .WithMany()
            .HasForeignKey(x => x.ParkingId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
