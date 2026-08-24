using System.Security.Claims;

namespace ParkingHub.Application.Contracts;

public interface ITokenService
{
    string GenerateAccessToken(string userId, string email, string role, Guid? parkingId);
    string GenerateRefreshToken();
    string HashToken(string token);
    ClaimsPrincipal? GetPrincipalFromToken(string token);
}
