using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ParkingHub.Domain.Spots;

namespace ParkingHub.Infrastructure.Persistence.Configurations;

public class FotoPlazaConfiguration : IEntityTypeConfiguration<FotoPlaza>
{
    public void Configure(EntityTypeBuilder<FotoPlaza> builder)
    {
        builder.ToTable("FotosPlaza");
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Url).IsRequired().HasMaxLength(2000);
        builder.Property(x => x.Descripcion).HasMaxLength(500);

        builder.HasIndex(x => new { x.PlazaId, x.Orden });
    }
}
