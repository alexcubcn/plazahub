using ParkingHub.SharedKernel;

namespace ParkingHub.Domain.Spots;

public class PlanoParking : BaseEntity<Guid>
{
    protected PlanoParking() { }

    public PlanoParking(Guid id) => Id = id;

    public Guid ParkingId { get; set; }
    public int Planta { get; set; }
    public string UrlImagen { get; set; } = string.Empty;
    public string SubidoPorId { get; set; } = string.Empty;
}
