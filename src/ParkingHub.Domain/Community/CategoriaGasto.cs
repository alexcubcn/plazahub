using ParkingHub.SharedKernel;

namespace ParkingHub.Domain.Community;

public class CategoriaGasto : BaseEntity<Guid>
{
    protected CategoriaGasto() { }

    public CategoriaGasto(Guid id) => Id = id;

    public Guid ParkingId { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
    public bool Activa { get; set; } = true;
}
