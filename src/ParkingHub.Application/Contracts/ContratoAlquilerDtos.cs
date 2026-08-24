using System.ComponentModel.DataAnnotations;

namespace ParkingHub.Application.Contracts;

public record CreateContratoRequest(
    [Required] Guid PlazaId,
    [Required] string InquilinoId,
    Guid? SolicitudId,
    [Required] DateTime FechaInicio,
    DateTime? FechaFin,
    [Required][Range(0.01, double.MaxValue)] decimal PrecioMensual,
    [MaxLength(1000)] string? NotasInternas
);

public record UpdateContratoRequest(
    [Range(0.01, double.MaxValue)] decimal? PrecioMensual,
    DateTime? FechaFin,
    [MaxLength(1000)] string? NotasInternas
);

public record UpdateContratoEstadoRequest(
    [Required] string Estado
);

public record ContratoAlquilerResponse(
    Guid Id,
    Guid PlazaId,
    string NumeroPlaza,
    string InquilinoId,
    string NombreInquilino,
    Guid? SolicitudId,
    DateTime FechaInicio,
    DateTime? FechaFin,
    decimal PrecioMensual,
    string Estado,
    string MetodoPagoConfigurado,
    string? NotasInternas,
    DateTime CreatedAt
);
