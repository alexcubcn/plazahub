using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ParkingHub.Domain.Community;

namespace ParkingHub.Infrastructure.Persistence.Configurations;

public class ComentarioIncidenciaConfiguration : IEntityTypeConfiguration<ComentarioIncidencia>
{
    public void Configure(EntityTypeBuilder<ComentarioIncidencia> builder)
    {
        builder.ToTable("comentarios_incidencia");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.AutorId).IsRequired().HasMaxLength(450);
        builder.Property(x => x.Texto).IsRequired().HasMaxLength(2000);
        builder.Property(x => x.CreadoEn).IsRequired();
    }
}
