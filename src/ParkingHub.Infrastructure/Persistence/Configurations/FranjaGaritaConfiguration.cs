using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ParkingHub.Domain.Garita;

namespace ParkingHub.Infrastructure.Persistence.Configurations;

public class FranjaGaritaConfiguration : IEntityTypeConfiguration<FranjaGarita>
{
    public void Configure(EntityTypeBuilder<FranjaGarita> builder)
    {
        builder.ToTable("franjas_garita");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.HoraInicio).IsRequired();
        builder.Property(x => x.HoraFin).IsRequired();

        builder.HasMany(x => x.Visitas)
            .WithOne(x => x.FranjaGarita)
            .HasForeignKey(x => x.FranjaGaritaId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(x => x.DiaGaritaId);
    }
}
