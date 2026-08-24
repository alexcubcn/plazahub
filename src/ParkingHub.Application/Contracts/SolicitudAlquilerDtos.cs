using System.ComponentModel.DataAnnotations;

namespace ParkingHub.Application.Contracts;

public record CreateSolicitudPublicaRequest(
    [Required][MaxLength(100)] string Nombre,
    [Required][EmailAddress][MaxLength(256)] string Email,
    [Required][MaxLength(20)] string Telefono,
    [MaxLength(500)] string? Mensaje
);

public record CreateSolicitudDirectaRequest(
    [Required][MaxLength(100)] string Nombre,
    [Required][EmailAddress][MaxLength(256)] string Email,
    [Required][MaxLength(20)] string Telefono,
    [MaxLength(500)] string? Mensaje,
    [Required] Guid PlazaId,
    bool AprobacionInmediata = false
);

public record UpdateSolicitudEstadoRequest(
    [Required] string Estado
);

public record SolicitudAlquilerResponse(
    Guid Id,
    Guid PlazaId,
    string NumeroPlaza,
    string Nombre,
    string Email,
    string Telefono,
    string? Mensaje,
    string Estado,
    Guid? InvitacionId,
    DateTime CreatedAt
);
