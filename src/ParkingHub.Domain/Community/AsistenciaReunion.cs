using ParkingHub.SharedKernel;

namespace ParkingHub.Domain.Community;

public class AsistenciaReunion : BaseEntity<Guid>
{
    protected AsistenciaReunion() { }

    public AsistenciaReunion(Guid id) => Id = id;

    public Guid ReunionId { get; set; }
    public string PropietarioUserId { get; set; } = string.Empty;
    public string Estado { get; set; } = EstadoAsistencia.Pendiente;

    public Reunion Reunion { get; set; } = null!;
}

public static class EstadoAsistencia
{
    public const string Pendiente = "PENDIENTE";
    public const string Confirmada = "CONFIRMADA";
    public const string Rechazada = "RECHAZADA";
}
