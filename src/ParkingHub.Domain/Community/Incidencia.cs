using ParkingHub.SharedKernel;

namespace ParkingHub.Domain.Community;

public class Incidencia : BaseEntity<Guid>
{
    protected Incidencia() { }

    public Incidencia(Guid id) => Id = id;

    public Guid ParkingId { get; set; }
    public string Titulo { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;
    public string Categoria { get; set; } = CategoriaIncidencia.Otra;
    public string Urgencia { get; set; } = UrgenciaIncidencia.Media;
    public string Estado { get; set; } = EstadoIncidencia.Abierta;
    public string AutorId { get; set; } = string.Empty;
    public string? AsignadaAId { get; set; }
    public string? Zona { get; set; }
    public DateTime CreadaEn { get; set; }
    public string? MotivoResolucion { get; set; }
    public DateTime? FechaResolucion { get; set; }
    public string? CerradoPorId { get; set; }

    public ICollection<AdjuntoIncidencia> Adjuntos { get; set; } = new List<AdjuntoIncidencia>();
    public ICollection<ComentarioIncidencia> Comentarios { get; set; } = new List<ComentarioIncidencia>();
}

public static class CategoriaIncidencia
{
    public const string Averia = "AVERIA";
    public const string Seguridad = "SEGURIDAD";
    public const string Limpieza = "LIMPIEZA";
    public const string Acceso = "ACCESO";
    public const string Otra = "OTRA";
}

public static class UrgenciaIncidencia
{
    public const string Baja = "BAJA";
    public const string Media = "MEDIA";
    public const string Alta = "ALTA";
    public const string Urgente = "URGENTE";
}

public static class EstadoIncidencia
{
    public const string Abierta = "ABIERTA";
    public const string EnProgreso = "EN_PROGRESO";
    public const string Resuelta = "RESUELTA";
    public const string Cerrada = "CERRADA";
}
