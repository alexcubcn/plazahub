using ParkingHub.SharedKernel;

namespace ParkingHub.Domain.Community;

public class LecturaComunicado : BaseEntity<Guid>
{
    protected LecturaComunicado() { }

    public LecturaComunicado(Guid id) => Id = id;

    public Guid ComunicadoId { get; set; }
    public string UserId { get; set; } = string.Empty;
    public DateTime FechaLectura { get; set; }

    public Comunicado Comunicado { get; set; } = null!;
}
