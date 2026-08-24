using ParkingHub.SharedKernel;

namespace ParkingHub.Domain.Community;

public class ConfiguracionComunidad : BaseEntity<Guid>
{
    protected ConfiguracionComunidad() { }

    public ConfiguracionComunidad(Guid id) => Id = id;

    public Guid ParkingId { get; set; }
    public int DiasGraciaMoroso { get; set; } = 5;
    public string? IbanComunidad { get; set; }
}
