using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ParkingHub.Domain.Parkings;

namespace ParkingHub.Infrastructure.Persistence.Configurations;

public class ConfiguracionTurnosConfiguration : IEntityTypeConfiguration<ConfiguracionTurnos>
{
    public void Configure(EntityTypeBuilder<ConfiguracionTurnos> builder)
    {
        builder.ToTable("ConfiguracionesTurnos");
        builder.HasKey(x => x.Id);
        builder.HasIndex(x => x.ParkingId).IsUnique();
        builder.Property(x => x.HorariosJson).IsRequired();
        builder.HasOne<Parking>()
            .WithMany()
            .HasForeignKey(x => x.ParkingId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
