using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ParkingHub.Domain.Spots;

namespace ParkingHub.Infrastructure.Persistence.Configurations;

public class PlazaParkingConfiguration : IEntityTypeConfiguration<PlazaParking>
{
    public void Configure(EntityTypeBuilder<PlazaParking> builder)
    {
        builder.ToTable("PlazasParking");
        builder.HasKey(x => x.Id);

        builder.Property(x => x.NumeroPlaza).IsRequired().HasMaxLength(20);
        builder.Property(x => x.Estado).IsRequired().HasMaxLength(20);

        builder.HasIndex(x => new { x.ParkingId, x.NumeroPlaza }).IsUnique();

        builder.HasOne(x => x.Propietario)
            .WithMany(p => p.Plazas)
            .HasForeignKey(x => x.PropietarioId)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Caracteristicas)
            .WithOne(c => c.Plaza)
            .HasForeignKey<CaracteristicasPlaza>(c => c.PlazaId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(x => x.Fotos)
            .WithOne(f => f.Plaza)
            .HasForeignKey(f => f.PlazaId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(x => x.AnunciosVenta)
            .WithOne(a => a.Plaza)
            .HasForeignKey(a => a.PlazaId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
