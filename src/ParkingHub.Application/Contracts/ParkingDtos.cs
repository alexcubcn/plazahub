using System.ComponentModel.DataAnnotations;

namespace ParkingHub.Application.Contracts;

public record CreateParkingRequest(
    [Required] string Slug,
    string? DominioCustom,
    [Required] string Plan,
    [Required] string AdminId
);

public record ParkingResponse(
    Guid Id,
    string Slug,
    string? DominioCustom,
    string Plan,
    string AdminId,
    DateTime CreatedAt,
    DateTime UpdatedAt
);

public record ParkingCurrentResponse(
    Guid Id,
    string Slug,
    string[] ModulosActivos,
    int[] Plantas
);
