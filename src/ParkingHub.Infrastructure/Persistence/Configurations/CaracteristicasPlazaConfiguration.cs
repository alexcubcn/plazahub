using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ParkingHub.Domain.Spots;

namespace ParkingHub.Infrastructure.Persistence.Configurations;

public class CaracteristicasPlazaConfiguration : IEntityTypeConfiguration<CaracteristicasPlaza>
{
    public void Configure(EntityTypeBuilder<CaracteristicasPlaza> builder)
    {
        builder.ToTable("CaracteristicasPlaza");
        builder.HasKey(x => x.Id);

        builder.Property(x => x.TiposVehiculoAceptados).HasMaxLength(100);
        builder.Property(x => x.TipoAcceso).HasMaxLength(20);
        builder.Property(x => x.DescripcionAdicional).HasMaxLength(1000);
        builder.Property(x => x.IndicacionesUbicacion).HasMaxLength(1000);
        builder.Property(x => x.IndicacionesActualizadasPorId).HasMaxLength(450);
        builder.Property(x => x.PlanoCoordenadasX).HasPrecision(5, 2);
        builder.Property(x => x.PlanoCoordenadasY).HasPrecision(5, 2);
    }
}
