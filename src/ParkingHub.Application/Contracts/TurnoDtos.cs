using System.ComponentModel.DataAnnotations;

namespace ParkingHub.Application.Contracts;

public record AbrirTurnoRequest;

public record CerrarTurnoRequest(
    [Required][Range(0, double.MaxValue)] decimal EfectivoCobrado,
    [Required][Range(0, double.MaxValue)] decimal EfectivoEntregadoPropietarios,
    [MaxLength(1000)] string? NotasCierre
);

public record TurnoResponse(
    Guid Id,
    Guid ParkingId,
    string GestorId,
    string NombreGestor,
    DateTime FechaInicio,
    DateTime? FechaFin,
    string Estado,
    decimal? EfectivoCobrado,
    decimal? EfectivoEntregadoPropietarios,
    decimal? EfectivoEnCajaCierre,
    string? NotasCierre,
    DateTime CreatedAt
);
