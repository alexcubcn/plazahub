using System.ComponentModel.DataAnnotations;

namespace PlazaHub.Application.Contracts;

public record UpsertConfiguracionTurnosRequest(
    [Required] int NumTurnos,
    [Required] string HorariosJson
);

public record ConfiguracionTurnosResponse(
    Guid Id,
    Guid ParkingId,
    int NumTurnos,
    string HorariosJson,
    DateTime CreatedAt,
    DateTime UpdatedAt
);
