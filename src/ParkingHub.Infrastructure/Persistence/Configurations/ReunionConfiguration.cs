using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ParkingHub.Domain.Community;

namespace ParkingHub.Infrastructure.Persistence.Configurations;

public class ReunionConfiguration : IEntityTypeConfiguration<Reunion>
{
    public void Configure(EntityTypeBuilder<Reunion> builder)
    {
        builder.ToTable("reuniones");
        builder.HasKey(r => r.Id);
        builder.Property(r => r.Titulo).HasMaxLength(200).IsRequired();
        builder.Property(r => r.Lugar).HasMaxLength(300).IsRequired();
        builder.Property(r => r.Modalidad).HasMaxLength(20).IsRequired();
        builder.Property(r => r.Estado).HasMaxLength(20).IsRequired();
        builder.Property(r => r.CreadaPorId).HasMaxLength(450).IsRequired();
        builder.HasIndex(r => r.ParkingId);

        builder.HasMany(r => r.Asistencias)
            .WithOne(a => a.Reunion)
            .HasForeignKey(a => a.ReunionId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

public class AsistenciaReunionConfiguration : IEntityTypeConfiguration<AsistenciaReunion>
{
    public void Configure(EntityTypeBuilder<AsistenciaReunion> builder)
    {
        builder.ToTable("asistencias_reunion");
        builder.HasKey(a => a.Id);
        builder.Property(a => a.PropietarioUserId).HasMaxLength(450).IsRequired();
        builder.Property(a => a.Estado).HasMaxLength(20).IsRequired();
        builder.HasIndex(a => new { a.ReunionId, a.PropietarioUserId }).IsUnique();
    }
}
