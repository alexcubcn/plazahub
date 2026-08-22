using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PlazaHub.Domain.Community;

namespace PlazaHub.Infrastructure.Persistence.Configurations;

public class ConfiguracionComunidadConfiguration : IEntityTypeConfiguration<ConfiguracionComunidad>
{
    public void Configure(EntityTypeBuilder<ConfiguracionComunidad> builder)
    {
        builder.ToTable("ConfiguracionComunidad");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.DiasGraciaMoroso).IsRequired().HasDefaultValue(5);
        builder.Property(x => x.IbanComunidad).HasMaxLength(34);

        builder.HasIndex(x => x.ParkingId)
            .IsUnique()
            .HasDatabaseName("UX_ConfiguracionComunidad_ParkingId");

        builder.HasOne<PlazaHub.Domain.Parkings.Parking>()
            .WithMany()
            .HasForeignKey(x => x.ParkingId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
