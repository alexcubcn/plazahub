using ParkingHub.SharedKernel;

namespace ParkingHub.Domain.Community;

public class ComentarioIncidencia : BaseEntity<Guid>
{
    protected ComentarioIncidencia() { }

    public ComentarioIncidencia(Guid id) => Id = id;

    public Guid IncidenciaId { get; set; }
    public string AutorId { get; set; } = string.Empty;
    public string Texto { get; set; } = string.Empty;
    public DateTime CreadoEn { get; set; }

    public Incidencia Incidencia { get; set; } = null!;
}
