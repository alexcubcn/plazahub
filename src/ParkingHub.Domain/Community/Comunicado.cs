using ParkingHub.SharedKernel;

namespace ParkingHub.Domain.Community;

public class Comunicado : BaseEntity<Guid>
{
    protected Comunicado() { }

    public Comunicado(Guid id) => Id = id;

    public Guid ParkingId { get; set; }
    public string Titulo { get; set; } = string.Empty;
    public string Cuerpo { get; set; } = string.Empty;
    public string Tipo { get; set; } = TipoComunicado.Informacion;
    public string Destinatarios { get; set; } = DestinatariosComunicado.Todos;
    public string AutorId { get; set; } = string.Empty;
    public DateTime PublicadoEn { get; set; }

    public ICollection<LecturaComunicado> Lecturas { get; set; } = new List<LecturaComunicado>();
}

public static class TipoComunicado
{
    public const string Circular = "CIRCULAR";
    public const string Aviso = "AVISO";
    public const string Informacion = "INFORMACION";
}

public static class DestinatariosComunicado
{
    public const string Propietarios = "PROPIETARIOS";
    public const string Inquilinos = "INQUILINOS";
    public const string Todos = "TODOS";
}
