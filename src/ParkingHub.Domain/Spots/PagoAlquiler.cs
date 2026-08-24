using ParkingHub.SharedKernel;

namespace ParkingHub.Domain.Spots;

public class PagoAlquiler : BaseEntity<Guid>
{
    protected PagoAlquiler() { }

    public PagoAlquiler(Guid id) => Id = id;

    public Guid ParkingId { get; set; }
    public Guid ContratoId { get; set; }
    public string InquilinoId { get; set; } = string.Empty;
    public string Periodo { get; set; } = string.Empty;
    public decimal Monto { get; set; }
    public string Metodo { get; set; } = MetodoPago.Efectivo;
    public string Estado { get; set; } = EstadoPago.Pendiente;
    public DateTime? FechaPago { get; set; }
    public string? StripePaymentId { get; set; }
    public string? Notas { get; set; }

    public ContratoAlquiler Contrato { get; set; } = null!;
}

public static class MetodoPago
{
    public const string Efectivo = "EFECTIVO";
    public const string BizumPropietario = "BIZUM_PROPIETARIO";
    public const string BizumParking = "BIZUM_PARKING";
}

public static class EstadoPago
{
    public const string Pendiente = "PENDIENTE";
    public const string EnGarita = "EN_GARITA";
    public const string EntregadoPropietario = "ENTREGADO_PROPIETARIO";
    public const string NotificadoPorInquilino = "NOTIFICADO_POR_INQUILINO";
    public const string Confirmado = "CONFIRMADO";
}
