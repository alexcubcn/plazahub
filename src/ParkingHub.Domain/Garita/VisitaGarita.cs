using ParkingHub.SharedKernel;

namespace ParkingHub.Domain.Garita;

public class VisitaGarita : BaseEntity<Guid>
{
    protected VisitaGarita() { }

    public VisitaGarita(Guid id) => Id = id;

    public Guid ParkingId { get; set; }
    public Guid FranjaGaritaId { get; set; }
    public string InquilinoId { get; set; } = string.Empty;
    public string Estado { get; set; } = EstadoVisitaGarita.Programada;
    public string? Nota { get; set; }
    public Guid? PagoAlquilerId { get; set; }
    public DateTime CreadaEn { get; set; }

    public FranjaGarita FranjaGarita { get; set; } = null!;
}

public static class EstadoVisitaGarita
{
    public const string Programada = "PROGRAMADA";
    public const string Cancelada = "CANCELADA";
}
