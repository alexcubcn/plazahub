using ParkingHub.SharedKernel;

namespace ParkingHub.Domain.Community;

public class VersionDocumento : BaseEntity<Guid>
{
    protected VersionDocumento() { }

    public VersionDocumento(Guid id) => Id = id;

    public Guid DocumentoId { get; set; }
    public int NumeroVersion { get; set; }
    public string RutaFichero { get; set; } = string.Empty;
    public string NombreFicheroOriginal { get; set; } = string.Empty;
    public long TamanioBytes { get; set; }
    public string SubidoPorId { get; set; } = string.Empty;
    public DateTime SubidoEn { get; set; }

    public DocumentoComunidad Documento { get; set; } = null!;
}
