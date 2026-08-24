using ParkingHub.Domain.Auth;
using ParkingHub.Domain.Parkings;
using ParkingHub.SharedKernel;

namespace ParkingHub.Domain.Spots;

public class SolicitudAlquiler : BaseEntity<Guid>
{
    protected SolicitudAlquiler() { }

    public SolicitudAlquiler(Guid id) => Id = id;

    public Guid ParkingId { get; set; }
    public Guid PlazaId { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Telefono { get; set; } = string.Empty;
    public string? Mensaje { get; set; }
    public string Estado { get; set; } = EstadoSolicitud.Pendiente;
    public Guid? InvitacionId { get; set; }

    public Parking Parking { get; set; } = null!;
    public PlazaParking Plaza { get; set; } = null!;
    public InvitacionRegistro? Invitacion { get; set; }
}

public static class EstadoSolicitud
{
    public const string Pendiente = "PENDIENTE";
    public const string Aprobada = "APROBADA";
    public const string Rechazada = "RECHAZADA";
    public const string Cancelada = "CANCELADA";
}
