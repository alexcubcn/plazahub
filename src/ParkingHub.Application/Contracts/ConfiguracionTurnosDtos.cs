using System.ComponentModel.DataAnnotations;

namespace ParkingHub.Application.Contracts;

public record HorarioTurnoDto(
    [Required] int Numero,
    [Required][MaxLength(50)] string Nombre,
    [Required] string HoraInicio,
    [Required] string HoraFin
);

public record UpsertConfiguracionTurnosRequest(
    [Required][Range(1, 10)] int NumTurnos,
    [Required][MinLength(1)] List<HorarioTurnoDto> Horarios
);

public record ConfiguracionTurnosResponse(
    Guid Id,
    Guid ParkingId,
    int NumTurnos,
    List<HorarioTurnoDto> Horarios,
    DateTime CreatedAt,
    DateTime UpdatedAt
);
