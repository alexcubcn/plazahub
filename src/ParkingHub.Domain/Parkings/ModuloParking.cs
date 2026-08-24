using ParkingHub.SharedKernel;

namespace ParkingHub.Domain.Parkings;

public class ModuloParking : AuditableEntity
{
    protected ModuloParking() { }

    public ModuloParking(Guid id) => Id = id;

    public Guid ParkingId { get; set; }
    public string Modulo { get; set; } = string.Empty;
    public bool Activo { get; set; }
}
