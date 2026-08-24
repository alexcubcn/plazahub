using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ParkingHub.Domain.Spots;

namespace ParkingHub.Infrastructure.Persistence.Configurations;

public class ContratoAlquilerConfiguration : IEntityTypeConfiguration<ContratoAlquiler>
{
    public void Configure(EntityTypeBuilder<ContratoAlquiler> builder)
    {
        builder.ToTable("ContratosAlquiler");
        builder.HasKey(x => x.Id);

        builder.Property(x => x.InquilinoId).IsRequired().HasMaxLength(450);
        builder.Property(x => x.Estado).IsRequired().HasMaxLength(20);
        builder.Property(x => x.MetodoPagoConfigurado).IsRequired().HasMaxLength(20).HasDefaultValue("EFECTIVO");
        builder.Property(x => x.PrecioMensual).HasPrecision(18, 2);
        builder.Property(x => x.NotasInternas).HasMaxLength(1000);

        builder.HasIndex(x => new { x.PlazaId, x.Estado })
            .HasDatabaseName("IX_ContratosAlquiler_PlazaId_Estado");

        builder.HasIndex(x => x.PlazaId)
            .HasFilter("\"Estado\" = 'ACTIVO'")
            .IsUnique()
            .HasDatabaseName("UX_ContratosAlquiler_PlazaId_Activo");

        builder.HasOne(x => x.Plaza)
            .WithMany()
            .HasForeignKey(x => x.PlazaId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Parking)
            .WithMany()
            .HasForeignKey(x => x.ParkingId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Solicitud)
            .WithMany()
            .HasForeignKey(x => x.SolicitudId)
            .OnDelete(DeleteBehavior.SetNull)
            .IsRequired(false);
    }
}
