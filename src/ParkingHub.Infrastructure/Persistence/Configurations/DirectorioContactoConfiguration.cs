using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ParkingHub.Domain.Community;

namespace ParkingHub.Infrastructure.Persistence.Configurations;

public class DirectorioContactoConfiguration : IEntityTypeConfiguration<DirectorioContacto>
{
    public void Configure(EntityTypeBuilder<DirectorioContacto> builder)
    {
        builder.ToTable("directorio_contactos");
        builder.HasKey(d => d.Id);
        builder.Property(d => d.Nombre).HasMaxLength(200).IsRequired();
        builder.Property(d => d.Telefono).HasMaxLength(30).IsRequired();
        builder.Property(d => d.Categoria).HasMaxLength(20).IsRequired();
        builder.Property(d => d.Email).HasMaxLength(200);
        builder.HasIndex(d => new { d.ParkingId, d.Orden });
    }
}
