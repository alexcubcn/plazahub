using ParkingHub.SharedKernel;

namespace ParkingHub.Domain.Community;

public class Reunion : BaseEntity<Guid>
{
    protected Reunion() { }

    public Reunion(Guid id) => Id = id;

    public Guid ParkingId { get; set; }
    public string Titulo { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
    public DateTime FechaHora { get; set; }
    public string Lugar { get; set; } = string.Empty;
    public string Modalidad { get; set; } = ModalidadReunion.Presencial;
    public string Estado { get; set; } = EstadoReunion.Convocada;
    public string? Acta { get; set; }
    public string CreadaPorId { get; set; } = string.Empty;

    public ICollection<AsistenciaReunion> Asistencias { get; set; } = new List<AsistenciaReunion>();
}

public static class ModalidadReunion
{
    public const string Presencial = "PRESENCIAL";
    public const string Online = "ONLINE";
    public const string Hibrida = "HIBRIDA";
}

public static class EstadoReunion
{
    public const string Convocada = "CONVOCADA";
    public const string Celebrada = "CELEBRADA";
    public const string Cancelada = "CANCELADA";
}
