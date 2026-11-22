using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ParkingHub.Domain.Community;
using ParkingHub.Domain.Parkings;

namespace ParkingHub.Infrastructure.Persistence.Configurations;

public class IncidenciaConfiguration : IEntityTypeConfiguration<Incidencia>
{
    public void Configure(EntityTypeBuilder<Incidencia> builder)
    {
        builder.ToTable("incidencias");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Titulo).IsRequired().HasMaxLength(200);
        builder.Property(x => x.Descripcion).IsRequired().HasMaxLength(2000);
        builder.Property(x => x.Categoria).IsRequired().HasMaxLength(20);
        builder.Property(x => x.Urgencia).IsRequired().HasMaxLength(10);
        builder.Property(x => x.Estado).IsRequired().HasMaxLength(20);
        builder.Property(x => x.AutorId).IsRequired().HasMaxLength(450);
        builder.Property(x => x.AsignadaAId).HasMaxLength(450);
        builder.Property(x => x.CreadaEn).IsRequired();
        builder.Property(x => x.MotivoResolucion).HasMaxLength(1000);
        builder.Property(x => x.CerradoPorId).HasMaxLength(450);

        builder.HasOne<Parking>()
            .WithMany()
            .HasForeignKey(x => x.ParkingId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(x => x.Adjuntos)
            .WithOne(x => x.Incidencia)
            .HasForeignKey(x => x.IncidenciaId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(x => x.Comentarios)
            .WithOne(x => x.Incidencia)
            .HasForeignKey(x => x.IncidenciaId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(x => x.ParkingId);
        builder.HasIndex(x => new { x.ParkingId, x.Estado });
    }
}
