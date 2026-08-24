using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ParkingHub.Domain.Spots;

namespace ParkingHub.Infrastructure.Persistence.Configurations;

public class TurnoConfiguration : IEntityTypeConfiguration<Turno>
{
    public void Configure(EntityTypeBuilder<Turno> builder)
    {
        builder.ToTable("Turnos");
        builder.HasKey(x => x.Id);

        builder.Property(x => x.GestorId).IsRequired().HasMaxLength(450);
        builder.Property(x => x.Estado).IsRequired().HasMaxLength(10);
        builder.Property(x => x.NotasCierre).HasMaxLength(1000);
        builder.Property(x => x.EfectivoCobrado).HasPrecision(18, 2);
        builder.Property(x => x.EfectivoEntregadoPropietarios).HasPrecision(18, 2);
        builder.Property(x => x.EfectivoEnCajaCierre).HasPrecision(18, 2);

        builder.HasIndex(x => new { x.ParkingId, x.Estado })
            .HasDatabaseName("IX_Turnos_ParkingId_Estado");

        builder.HasIndex(x => x.ParkingId)
            .HasFilter("\"Estado\" = 'ACTIVO'")
            .IsUnique()
            .HasDatabaseName("UX_Turnos_ParkingId_Activo");

        builder.HasOne(x => x.Parking)
            .WithMany()
            .HasForeignKey(x => x.ParkingId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
