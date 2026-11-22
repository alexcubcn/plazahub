using ParkingHub.SharedKernel;

namespace ParkingHub.Domain.Garita;

public class FranjaGarita : BaseEntity<Guid>
{
    protected FranjaGarita() { }

    public FranjaGarita(Guid id) => Id = id;

    public Guid DiaGaritaId { get; set; }
    public TimeOnly HoraInicio { get; set; }
    public TimeOnly HoraFin { get; set; }

    public DiaGarita DiaGarita { get; set; } = null!;
    public ICollection<VisitaGarita> Visitas { get; set; } = new List<VisitaGarita>();
}
