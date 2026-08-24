using ParkingHub.SharedKernel;

namespace ParkingHub.Domain.Community;

public class AdjuntoIncidencia : BaseEntity<Guid>
{
    protected AdjuntoIncidencia() { }

    public AdjuntoIncidencia(Guid id) => Id = id;

    public Guid IncidenciaId { get; set; }
    public string RutaFichero { get; set; } = string.Empty;
    public string NombreFicheroOriginal { get; set; } = string.Empty;
    public long TamanioBytes { get; set; }
    public DateTime SubidoEn { get; set; }

    public Incidencia Incidencia { get; set; } = null!;
}
