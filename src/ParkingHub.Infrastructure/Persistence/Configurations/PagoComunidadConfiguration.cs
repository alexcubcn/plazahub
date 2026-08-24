using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ParkingHub.Domain.Community;

namespace ParkingHub.Infrastructure.Persistence.Configurations;

public class PagoComunidadConfiguration : IEntityTypeConfiguration<PagoComunidad>
{
    public void Configure(EntityTypeBuilder<PagoComunidad> builder)
    {
        builder.ToTable("PagosComunidad");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Periodo).HasMaxLength(7);
        builder.Property(x => x.Importe).HasPrecision(18, 2);
        builder.Property(x => x.Estado).IsRequired().HasMaxLength(20);

        builder.HasIndex(x => x.ParkingId).HasDatabaseName("IX_PagosComunidad_ParkingId");

        // Unique: one payment per (Concepto, Propietario, Periodo) for periodic quotas
        builder.HasIndex(x => new { x.ConceptoId, x.PropietarioId, x.Periodo })
            .IsUnique()
            .HasFilter("\"Periodo\" IS NOT NULL")
            .HasDatabaseName("UX_PagosComunidad_Concepto_Propietario_Periodo");

        // Unique: one payment per (Concepto, Propietario) for one-off derramas
        builder.HasIndex(x => new { x.ConceptoId, x.PropietarioId })
            .IsUnique()
            .HasFilter("\"Periodo\" IS NULL")
            .HasDatabaseName("UX_PagosComunidad_Concepto_Propietario_Sin_Periodo");

        builder.HasOne(x => x.Concepto)
            .WithMany()
            .HasForeignKey(x => x.ConceptoId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Propietario)
            .WithMany()
            .HasForeignKey(x => x.PropietarioId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
