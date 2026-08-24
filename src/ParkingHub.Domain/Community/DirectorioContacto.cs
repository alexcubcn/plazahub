using ParkingHub.SharedKernel;

namespace ParkingHub.Domain.Community;

public class DirectorioContacto : BaseEntity<Guid>
{
    protected DirectorioContacto() { }

    public DirectorioContacto(Guid id) => Id = id;

    public Guid ParkingId { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Telefono { get; set; } = string.Empty;
    public string Categoria { get; set; } = CategoriaContacto.Otro;
    public string? Descripcion { get; set; }
    public string? Email { get; set; }
    public int Orden { get; set; }
    public bool Activo { get; set; } = true;
}

public static class CategoriaContacto
{
    public const string Mantenimiento = "MANTENIMIENTO";
    public const string Seguridad = "SEGURIDAD";
    public const string Servicios = "SERVICIOS";
    public const string Emergencias = "EMERGENCIAS";
    public const string Otro = "OTRO";
}
