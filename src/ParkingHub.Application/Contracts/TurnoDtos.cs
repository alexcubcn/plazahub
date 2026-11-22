using System.ComponentModel.DataAnnotations;

namespace ParkingHub.Application.Contracts;

public record AbrirTurnoRequest;

public record CerrarTurnoRequest(
    decimal? EfectivoCobrado,
    decimal? EfectivoEntregadoPropietarios,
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
    string TipoTurno,
    decimal? EfectivoCobrado,
    decimal? EfectivoEntregadoPropietarios,
    decimal? EfectivoEnCajaCierre,
    string? NotasCierre,
    DateTime CreatedAt,
    bool SinDisponibilidadProximos7Dias = false
);
