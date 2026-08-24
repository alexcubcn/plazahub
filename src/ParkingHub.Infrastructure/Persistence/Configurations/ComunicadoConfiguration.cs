using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ParkingHub.Domain.Community;

namespace ParkingHub.Infrastructure.Persistence.Configurations;

public class ComunicadoConfiguration : IEntityTypeConfiguration<Comunicado>
{
    public void Configure(EntityTypeBuilder<Comunicado> builder)
    {
        builder.ToTable("comunicados");
        builder.HasKey(c => c.Id);
        builder.Property(c => c.Titulo).HasMaxLength(200).IsRequired();
        builder.Property(c => c.Cuerpo).IsRequired();
        builder.Property(c => c.Tipo).HasMaxLength(20).IsRequired();
        builder.Property(c => c.Destinatarios).HasMaxLength(20).IsRequired();
        builder.Property(c => c.AutorId).HasMaxLength(450).IsRequired();
        builder.HasIndex(c => c.ParkingId);

        builder.HasMany(c => c.Lecturas)
            .WithOne(l => l.Comunicado)
            .HasForeignKey(l => l.ComunicadoId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

public class LecturaComunicadoConfiguration : IEntityTypeConfiguration<LecturaComunicado>
{
    public void Configure(EntityTypeBuilder<LecturaComunicado> builder)
    {
        builder.ToTable("lecturas_comunicado");
        builder.HasKey(l => l.Id);
        builder.Property(l => l.UserId).HasMaxLength(450).IsRequired();
        builder.HasIndex(l => new { l.ComunicadoId, l.UserId }).IsUnique();
    }
}
