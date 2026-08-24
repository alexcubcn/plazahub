using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ParkingHub.Domain.Spots;

namespace ParkingHub.Infrastructure.Persistence.Configurations;

public class PlanoParkingConfiguration : IEntityTypeConfiguration<PlanoParking>
{
    public void Configure(EntityTypeBuilder<PlanoParking> builder)
    {
        builder.ToTable("PlanosParking");
        builder.HasKey(x => x.Id);

        builder.Property(x => x.UrlImagen).IsRequired().HasMaxLength(2000);
        builder.Property(x => x.SubidoPorId).IsRequired().HasMaxLength(450);

        builder.HasIndex(x => new { x.ParkingId, x.Planta }).IsUnique();
    }
}
