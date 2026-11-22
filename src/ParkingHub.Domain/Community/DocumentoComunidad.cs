using ParkingHub.SharedKernel;

namespace ParkingHub.Domain.Community;

public class DocumentoComunidad : BaseEntity<Guid>
{
    protected DocumentoComunidad() { }

    public DocumentoComunidad(Guid id) => Id = id;

    public Guid ParkingId { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Tipo { get; set; } = TipoDocumento.Otro;
    public string? Descripcion { get; set; }
    public bool VisibleParaInquilinos { get; set; } = false;
    public Guid? VersionVigenteId { get; set; }

    public ICollection<VersionDocumento> Versiones { get; set; } = new List<VersionDocumento>();
}

public static class TipoDocumento
{
    public const string Estatutos = "ESTATUTOS";
    public const string Reglamento = "REGLAMENTO";
    public const string ActaReunion = "ACTA_REUNION";
    public const string Otro = "OTRO";
}
