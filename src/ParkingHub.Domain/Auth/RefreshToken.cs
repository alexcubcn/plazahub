using ParkingHub.SharedKernel;

namespace ParkingHub.Domain.Auth;

public class RefreshToken : BaseEntity<Guid>
{
    protected RefreshToken() { }

    public RefreshToken(Guid id) => Id = id;

    public string UserId { get; set; } = string.Empty;
    public string TokenHash { get; set; } = string.Empty;
    public DateTime ExpiresAt { get; set; }
    public DateTime? RevokedAt { get; set; }
    public Guid? ReplacedById { get; set; }

    public bool IsExpired => DateTime.UtcNow >= ExpiresAt;
    public bool IsRevoked => RevokedAt.HasValue;
    public bool IsActive => !IsRevoked && !IsExpired;
}
