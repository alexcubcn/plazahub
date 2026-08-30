using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ParkingHub.Domain.Parkings;

namespace ParkingHub.Infrastructure.Persistence.Configurations;

public class ParkingConfiguration : IEntityTypeConfiguration<Parking>
{
    private static readonly JsonSerializerOptions JsonOpts = new();

    public void Configure(EntityTypeBuilder<Parking> builder)
    {
        builder.ToTable("Parkings");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Slug).IsRequired().HasMaxLength(100);
        builder.HasIndex(x => x.Slug).IsUnique();
        builder.Property(x => x.Plan).IsRequired().HasMaxLength(20);
        builder.Property(x => x.AdminId).HasMaxLength(450);
        builder.Property(x => x.Estado).IsRequired().HasMaxLength(20).HasDefaultValue("ACTIVO");
        builder.Property(x => x.DominioCustom).HasMaxLength(255);
        builder.Property(x => x.Plantas)
            .HasColumnType("jsonb")
            .HasConversion(
                v => JsonSerializer.Serialize(v, JsonOpts),
                v => JsonSerializer.Deserialize<List<int>>(v, JsonOpts) ?? new List<int>())
            .HasDefaultValueSql("'[]'::jsonb");
        builder.Property(x => x.AlturaMaximaMetros).HasPrecision(4, 2);
        builder.Property(x => x.AnchoMaximoMetros).HasPrecision(4, 2);
        builder.Property(x => x.PrefijoPlaza).HasMaxLength(10);
        builder.Property(x => x.SeparadorPlaza).HasMaxLength(2);
        builder.Property(x => x.DigitosPlaza).HasDefaultValue(0);
    }
}
