using ParkingHub.Domain.Parkings;
using ParkingHub.SharedKernel;

namespace ParkingHub.Domain.Spots;

public class ContratoAlquiler : BaseEntity<Guid>
{
    protected ContratoAlquiler() { }

    public ContratoAlquiler(Guid id) => Id = id;

    public Guid ParkingId { get; set; }
    public Guid PlazaId { get; set; }
    public string InquilinoId { get; set; } = string.Empty;
    public Guid? SolicitudId { get; set; }
    public DateTime FechaInicio { get; set; }
    public DateTime? FechaFin { get; set; }
    public decimal PrecioMensual { get; set; }
    public string Estado { get; set; } = EstadoContrato.Activo;
    public string MetodoPagoConfigurado { get; set; } = MetodoPago.Efectivo;
    public string? NotasInternas { get; set; }

    public Parking Parking { get; set; } = null!;
    public PlazaParking Plaza { get; set; } = null!;
    public SolicitudAlquiler? Solicitud { get; set; }
}

public static class EstadoContrato
{
    public const string Activo = "ACTIVO";
    public const string Finalizado = "FINALIZADO";
    public const string Cancelado = "CANCELADO";
}
