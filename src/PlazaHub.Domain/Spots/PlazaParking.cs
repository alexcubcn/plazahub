using PlazaHub.SharedKernel;

namespace PlazaHub.Domain.Spots;

public class PlazaParking : BaseEntity<Guid>
{
    protected PlazaParking() { }

    public PlazaParking(Guid id) => Id = id;

    public Guid ParkingId { get; set; }
    public string PropietarioId { get; set; } = string.Empty;
    public bool DelegadaAGestor { get; set; } = false;
}
