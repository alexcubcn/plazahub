using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ParkingHub.Domain.Community;
using ParkingHub.Domain.Parkings;

namespace ParkingHub.Infrastructure.Persistence.Configurations;

public class SugerenciaQuejaConfiguration : IEntityTypeConfiguration<SugerenciaQueja>
{
    public void Configure(EntityTypeBuilder<SugerenciaQueja> builder)
    {
        builder.ToTable("sugerencias_quejas");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Tipo).IsRequired().HasMaxLength(20);
        builder.Property(x => x.Contenido).IsRequired().HasMaxLength(3000);
        builder.Property(x => x.AutorId).HasMaxLength(450); // nullable: anonima
        builder.Property(x => x.Anonima).IsRequired();
        builder.Property(x => x.Estado).IsRequired().HasMaxLength(20);
        builder.Property(x => x.NotaRespuesta).HasMaxLength(2000);
        builder.Property(x => x.CreadaEn).IsRequired();

        builder.HasOne<Parking>()
            .WithMany()
            .HasForeignKey(x => x.ParkingId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(x => x.ParkingId);
        builder.HasIndex(x => new { x.ParkingId, x.Estado });
    }
}
