using ParkingHub.SharedKernel;

namespace ParkingHub.Domain.Community;

public class SugerenciaQueja : BaseEntity<Guid>
{
    protected SugerenciaQueja() { }

    public SugerenciaQueja(Guid id) => Id = id;

    public Guid ParkingId { get; set; }
    public string Tipo { get; set; } = TipoSugerencia.Sugerencia;
    public string Contenido { get; set; } = string.Empty;
    public string? AutorId { get; set; }
    public bool Anonima { get; set; }
    public string Estado { get; set; } = EstadoSugerencia.Recibida;
    public string? NotaRespuesta { get; set; }
    public DateTime CreadaEn { get; set; }
}

public static class TipoSugerencia
{
    public const string Queja = "QUEJA";
    public const string Sugerencia = "SUGERENCIA";
}

public static class EstadoSugerencia
{
    public const string Recibida = "RECIBIDA";
    public const string EnRevision = "EN_REVISION";
    public const string Resuelta = "RESUELTA";
    public const string Archivada = "ARCHIVADA";
}
