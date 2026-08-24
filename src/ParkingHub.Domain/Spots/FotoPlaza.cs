using ParkingHub.SharedKernel;

namespace ParkingHub.Domain.Spots;

public class FotoPlaza : BaseEntity<Guid>
{
    protected FotoPlaza() { }

    public FotoPlaza(Guid id) => Id = id;

    public Guid PlazaId { get; set; }
    public string Url { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
    public int Orden { get; set; }

    public PlazaParking Plaza { get; set; } = null!;
}
