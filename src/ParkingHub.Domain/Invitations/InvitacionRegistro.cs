using ParkingHub.SharedKernel;

namespace ParkingHub.Domain.Auth;

public class InvitacionRegistro : BaseEntity<Guid>
{
    protected InvitacionRegistro() { }

    public InvitacionRegistro(Guid id) => Id = id;

    public string EmailDestino { get; set; } = string.Empty;
    public string RolDestino { get; set; } = string.Empty;
    public Guid ParkingId { get; set; }
    public string InvitadoPorId { get; set; } = string.Empty;
    public Guid Token { get; set; }
    public DateTime ExpiraEn { get; set; }
    public DateTime? UsadoEn { get; set; }

    public bool IsExpired => DateTime.UtcNow >= ExpiraEn;
    public bool IsUsed => UsadoEn.HasValue;
    public bool IsValid => !IsExpired && !IsUsed;
}
