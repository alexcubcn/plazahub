using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ParkingHub.Domain.Spots;

namespace ParkingHub.Infrastructure.Persistence.Configurations;

public class PagoAlquilerConfiguration : IEntityTypeConfiguration<PagoAlquiler>
{
    public void Configure(EntityTypeBuilder<PagoAlquiler> builder)
    {
        builder.ToTable("PagosAlquiler");
        builder.HasKey(x => x.Id);

        builder.Property(x => x.InquilinoId).IsRequired().HasMaxLength(450);
        builder.Property(x => x.Periodo).IsRequired().HasMaxLength(7);
        builder.Property(x => x.Metodo).IsRequired().HasMaxLength(20);
        builder.Property(x => x.Estado).IsRequired().HasMaxLength(30);
        builder.Property(x => x.Monto).HasPrecision(18, 2);
        builder.Property(x => x.StripePaymentId).HasMaxLength(200);
        builder.Property(x => x.Notas).HasMaxLength(1000);

        builder.HasIndex(x => x.ParkingId)
            .HasDatabaseName("IX_PagosAlquiler_ParkingId");

        builder.HasIndex(x => new { x.ContratoId, x.Periodo })
            .IsUnique()
            .HasDatabaseName("UX_PagosAlquiler_Contrato_Periodo");

        builder.HasOne(x => x.Contrato)
            .WithMany()
            .HasForeignKey(x => x.ContratoId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
