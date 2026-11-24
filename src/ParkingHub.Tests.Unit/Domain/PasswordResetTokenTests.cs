using FluentAssertions;
using ParkingHub.Domain.Auth;

namespace ParkingHub.Tests.Unit.Domain;

public class PasswordResetTokenTests
{
    [Fact]
    public void Token_Recien_Creado_Es_Valido()
    {
        var token = new PasswordResetToken(Guid.NewGuid())
        {
            UserId = "user-1",
            TokenHash = "hash",
            ExpiresAt = DateTime.UtcNow.AddHours(1),
            UsedAt = null
        };

        token.IsValid.Should().BeTrue();
        token.IsExpired.Should().BeFalse();
        token.IsUsed.Should().BeFalse();
    }

    [Fact]
    public void Token_Expirado_No_Es_Valido()
    {
        var token = new PasswordResetToken(Guid.NewGuid())
        {
            UserId = "user-1",
            TokenHash = "hash",
            ExpiresAt = DateTime.UtcNow.AddHours(-1),
            UsedAt = null
        };

        token.IsExpired.Should().BeTrue();
        token.IsValid.Should().BeFalse();
    }

    [Fact]
    public void Token_Usado_No_Es_Valido()
    {
        var token = new PasswordResetToken(Guid.NewGuid())
        {
            UserId = "user-1",
            TokenHash = "hash",
            ExpiresAt = DateTime.UtcNow.AddHours(1),
            UsedAt = DateTime.UtcNow.AddMinutes(-5)
        };

        token.IsUsed.Should().BeTrue();
        token.IsValid.Should().BeFalse();
    }

    [Fact]
    public void Token_Expirado_Y_Usado_No_Es_Valido()
    {
        var token = new PasswordResetToken(Guid.NewGuid())
        {
            UserId = "user-1",
            TokenHash = "hash",
            ExpiresAt = DateTime.UtcNow.AddHours(-1),
            UsedAt = DateTime.UtcNow.AddHours(-2)
        };

        token.IsExpired.Should().BeTrue();
        token.IsUsed.Should().BeTrue();
        token.IsValid.Should().BeFalse();
    }
}
