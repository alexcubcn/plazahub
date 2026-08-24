using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ParkingHub.Domain.Spots;

namespace ParkingHub.Infrastructure.Persistence.Configurations;

public class PropietarioProfileConfiguration : IEntityTypeConfiguration<PropietarioProfile>
{
    public void Configure(EntityTypeBuilder<PropietarioProfile> builder)
    {
        builder.ToTable("Propietarios");
        builder.HasKey(x => x.Id);

        builder.Property(x => x.NombreCompleto).IsRequired().HasMaxLength(200);
        builder.Property(x => x.Nif).IsRequired().HasMaxLength(20);
        builder.Property(x => x.Telefono).IsRequired().HasMaxLength(30);
        builder.Property(x => x.Email).IsRequired().HasMaxLength(256);
        builder.Property(x => x.Iban).HasMaxLength(34);
        builder.Property(x => x.Direccion).HasMaxLength(500);
        builder.Property(x => x.UserId).HasMaxLength(450);

        builder.HasIndex(x => new { x.ParkingId, x.Nif }).IsUnique();
        builder.HasIndex(x => new { x.ParkingId, x.Email }).IsUnique();
    }
}
