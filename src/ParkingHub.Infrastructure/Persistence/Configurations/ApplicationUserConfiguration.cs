using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ParkingHub.Domain.Parkings;
using ParkingHub.Infrastructure.Auth;

namespace ParkingHub.Infrastructure.Persistence.Configurations;

public class ApplicationUserConfiguration : IEntityTypeConfiguration<ApplicationUser>
{
    public void Configure(EntityTypeBuilder<ApplicationUser> builder)
    {
        builder.HasOne<Parking>()
            .WithMany()
            .HasForeignKey(u => u.ParkingId)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
