using ParkingHub.SharedKernel;

namespace ParkingHub.Domain.Spots;

public class PropietarioProfile : AuditableEntity
{
    protected PropietarioProfile() { }

    public PropietarioProfile(Guid id) => Id = id;

    public Guid ParkingId { get; set; }
    public string? UserId { get; set; }
    public string NombreCompleto { get; set; } = string.Empty;
    public string Nif { get; set; } = string.Empty;
    public string Telefono { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Iban { get; set; }
    public string? Direccion { get; set; }
    public string? Notas { get; set; }

    public ICollection<PlazaParking> Plazas { get; set; } = [];
}
