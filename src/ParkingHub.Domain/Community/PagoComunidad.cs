using ParkingHub.Domain.Spots;
using ParkingHub.SharedKernel;

namespace ParkingHub.Domain.Community;

public class PagoComunidad : BaseEntity<Guid>
{
    protected PagoComunidad() { }

    public PagoComunidad(Guid id) => Id = id;

    public Guid ParkingId { get; set; }
    public Guid ConceptoId { get; set; }
    public Guid PropietarioId { get; set; }
    public string? Periodo { get; set; }
    public decimal Importe { get; set; }
    public string Estado { get; set; } = EstadoPagoComunidad.Pendiente;
    public DateTime FechaVencimiento { get; set; }
    public DateTime? FechaPago { get; set; }

    public ConceptoComunidad Concepto { get; set; } = null!;
    public PropietarioProfile Propietario { get; set; } = null!;
}

public static class EstadoPagoComunidad
{
    public const string Pendiente = "PENDIENTE";
    public const string Pagada = "PAGADA";
    public const string Moroso = "MOROSO";
}
