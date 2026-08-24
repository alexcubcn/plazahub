using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ParkingHub.Domain.Spots;

namespace ParkingHub.Infrastructure.Persistence.Configurations;

public class SolicitudAlquilerConfiguration : IEntityTypeConfiguration<SolicitudAlquiler>
{
    public void Configure(EntityTypeBuilder<SolicitudAlquiler> builder)
    {
        builder.ToTable("SolicitudesAlquiler");
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Nombre).IsRequired().HasMaxLength(100);
        builder.Property(x => x.Email).IsRequired().HasMaxLength(256);
        builder.Property(x => x.Telefono).IsRequired().HasMaxLength(20);
        builder.Property(x => x.Mensaje).HasMaxLength(500);
        builder.Property(x => x.Estado).IsRequired().HasMaxLength(20);

        builder.HasIndex(x => new { x.PlazaId, x.Estado })
            .HasDatabaseName("IX_SolicitudesAlquiler_PlazaId_Estado");

        builder.HasIndex(x => x.PlazaId)
            .HasFilter("\"Estado\" = 'APROBADA'")
            .IsUnique()
            .HasDatabaseName("UX_SolicitudesAlquiler_PlazaId_Aprobada");

        builder.HasOne(x => x.Plaza)
            .WithMany()
            .HasForeignKey(x => x.PlazaId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Parking)
            .WithMany()
            .HasForeignKey(x => x.ParkingId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Invitacion)
            .WithMany()
            .HasForeignKey(x => x.InvitacionId)
            .OnDelete(DeleteBehavior.SetNull)
            .IsRequired(false);
    }
}
