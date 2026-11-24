using ParkingHub.SharedKernel;

namespace ParkingHub.Domain.Auth;

public class PasswordResetToken : BaseEntity<Guid>
{
    protected PasswordResetToken() { }

    public PasswordResetToken(Guid id) => Id = id;

    public string UserId { get; set; } = string.Empty;
    public string TokenHash { get; set; } = string.Empty;
    public DateTime ExpiresAt { get; set; }
    public DateTime? UsedAt { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public bool IsExpired => DateTime.UtcNow >= ExpiresAt;
    public bool IsUsed => UsedAt.HasValue;
    public bool IsValid => !IsExpired && !IsUsed;
}
