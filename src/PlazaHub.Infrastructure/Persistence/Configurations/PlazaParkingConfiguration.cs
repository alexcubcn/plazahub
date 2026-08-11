using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PlazaHub.Domain.Spots;

namespace PlazaHub.Infrastructure.Persistence.Configurations;

public class PlazaParkingConfiguration : IEntityTypeConfiguration<PlazaParking>
{
    public void Configure(EntityTypeBuilder<PlazaParking> builder)
    {
        builder.ToTable("PlazasParking");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.PropietarioId).IsRequired().HasMaxLength(450);
        builder.HasOne<PlazaHub.Infrastructure.Auth.ApplicationUser>()
            .WithMany()
            .HasForeignKey(x => x.PropietarioId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
