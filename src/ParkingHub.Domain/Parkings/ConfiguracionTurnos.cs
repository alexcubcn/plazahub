using ParkingHub.SharedKernel;

namespace ParkingHub.Domain.Parkings;

public class ConfiguracionTurnos : AuditableEntity
{
    protected ConfiguracionTurnos() { }

    public ConfiguracionTurnos(Guid id) => Id = id;

    public Guid ParkingId { get; set; }
    public int NumTurnos { get; set; }
    public string HorariosJson { get; set; } = string.Empty;
    public int MaxDiasAntelacion { get; set; } = 30;
    public string? MaxDiasAntelacionActualizadoPorId { get; set; }
    public DateTime? MaxDiasAntelacionActualizadoEn { get; set; }
}
