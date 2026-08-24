using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ParkingHub.Domain.Community;

namespace ParkingHub.Infrastructure.Persistence.Configurations;

public class DocumentoComunidadConfiguration : IEntityTypeConfiguration<DocumentoComunidad>
{
    public void Configure(EntityTypeBuilder<DocumentoComunidad> builder)
    {
        builder.ToTable("documentos_comunidad");
        builder.HasKey(d => d.Id);
        builder.Property(d => d.Nombre).HasMaxLength(200).IsRequired();
        builder.Property(d => d.Tipo).HasMaxLength(20).IsRequired();
        builder.HasIndex(d => d.ParkingId);

        builder.HasMany(d => d.Versiones)
            .WithOne(v => v.Documento)
            .HasForeignKey(v => v.DocumentoId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

public class VersionDocumentoConfiguration : IEntityTypeConfiguration<VersionDocumento>
{
    public void Configure(EntityTypeBuilder<VersionDocumento> builder)
    {
        builder.ToTable("versiones_documento");
        builder.HasKey(v => v.Id);
        builder.Property(v => v.RutaFichero).HasMaxLength(500).IsRequired();
        builder.Property(v => v.NombreFicheroOriginal).HasMaxLength(255).IsRequired();
        builder.Property(v => v.SubidoPorId).HasMaxLength(450).IsRequired();
        builder.HasIndex(v => new { v.DocumentoId, v.NumeroVersion }).IsUnique();
    }
}
