namespace ParkingHub.SharedKernel;

public abstract class AuditableEntity : BaseEntity<Guid>
{
    public string? CreatedBy { get; set; }
    public string? UpdatedBy { get; set; }
}
