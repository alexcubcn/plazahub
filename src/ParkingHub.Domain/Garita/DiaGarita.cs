using ParkingHub.SharedKernel;

namespace ParkingHub.Domain.Garita;

public class DiaGarita : BaseEntity<Guid>
{
    protected DiaGarita() { }

    public DiaGarita(Guid id) => Id = id;

    public Guid ParkingId { get; set; }
    public DateOnly Fecha { get; set; }
    public string CreadoPorId { get; set; } = string.Empty;
    public DateTime CreadoEn { get; set; }

    public ICollection<FranjaGarita> Franjas { get; set; } = new List<FranjaGarita>();
}
