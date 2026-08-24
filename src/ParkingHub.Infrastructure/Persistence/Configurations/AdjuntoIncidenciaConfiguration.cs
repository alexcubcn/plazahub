using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ParkingHub.Domain.Community;

namespace ParkingHub.Infrastructure.Persistence.Configurations;

public class AdjuntoIncidenciaConfiguration : IEntityTypeConfiguration<AdjuntoIncidencia>
{
    public void Configure(EntityTypeBuilder<AdjuntoIncidencia> builder)
    {
        builder.ToTable("adjuntos_incidencia");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.RutaFichero).IsRequired().HasMaxLength(500);
        builder.Property(x => x.NombreFicheroOriginal).IsRequired().HasMaxLength(255);
        builder.Property(x => x.TamanioBytes).IsRequired();
        builder.Property(x => x.SubidoEn).IsRequired();
    }
}
