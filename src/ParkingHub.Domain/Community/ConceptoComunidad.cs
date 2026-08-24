using ParkingHub.SharedKernel;

namespace ParkingHub.Domain.Community;

public class ConceptoComunidad : BaseEntity<Guid>
{
    protected ConceptoComunidad() { }

    public ConceptoComunidad(Guid id) => Id = id;

    public Guid ParkingId { get; set; }
    public string Titulo { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
    public string Tipo { get; set; } = TipoConcepto.CuotaPeriodica;
    public string? Periodicidad { get; set; }
    public decimal Importe { get; set; }
    public DateTime FechaInicio { get; set; }
    public DateTime? FechaFin { get; set; }
    public string Estado { get; set; } = EstadoConcepto.Activo;
}

public static class TipoConcepto
{
    public const string CuotaPeriodica = "CUOTA_PERIODICA";
    public const string Derrama = "DERRAMA";
}

public static class PeriodicidadConcepto
{
    public const string Mensual = "MENSUAL";
    public const string Trimestral = "TRIMESTRAL";
    public const string Anual = "ANUAL";
}

public static class EstadoConcepto
{
    public const string Activo = "ACTIVO";
    public const string Inactivo = "INACTIVO";
}
