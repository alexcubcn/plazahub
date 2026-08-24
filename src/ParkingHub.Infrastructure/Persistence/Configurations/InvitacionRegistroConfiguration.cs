using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ParkingHub.Domain.Auth;

namespace ParkingHub.Infrastructure.Persistence.Configurations;

public class InvitacionRegistroConfiguration : IEntityTypeConfiguration<InvitacionRegistro>
{
    public void Configure(EntityTypeBuilder<InvitacionRegistro> builder)
    {
        builder.HasKey(x => x.Id);
        builder.HasIndex(x => x.Token).IsUnique();
        builder.Property(x => x.EmailDestino).IsRequired().HasMaxLength(256);
        builder.Property(x => x.RolDestino).IsRequired().HasMaxLength(50);
        builder.Property(x => x.InvitadoPorId).IsRequired().HasMaxLength(450);
    }
}
