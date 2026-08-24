using System.ComponentModel.DataAnnotations;

namespace ParkingHub.Application.Contracts;

public record CrearConceptoRequest(
    [Required][MaxLength(200)] string Titulo,
    [Required] string Tipo,
    [Required][Range(0.01, double.MaxValue)] decimal Importe,
    [Required] DateTime FechaInicio,
    [MaxLength(1000)] string? Descripcion,
    string? Periodicidad,
    DateTime? FechaFin
);

public record ConceptoComunidadResponse(
    Guid Id,
    Guid ParkingId,
    string Titulo,
    string? Descripcion,
    string Tipo,
    string? Periodicidad,
    decimal Importe,
    DateTime FechaInicio,
    DateTime? FechaFin,
    string Estado,
    int PagosGenerados,
    DateTime CreatedAt
);

public record PagoComunidadResponse(
    Guid Id,
    Guid ParkingId,
    Guid ConceptoId,
    string TituloConcepto,
    Guid PropietarioId,
    string NombrePropietario,
    string? Periodo,
    decimal Importe,
    string Estado,
    DateTime FechaVencimiento,
    DateTime? FechaPago,
    DateTime CreatedAt
);

public record ActualizarEstadoPagoComunidadRequest(
    [Required] string Estado
);

public record ConfiguracionComunidadResponse(
    int DiasGraciaMoroso,
    string? IbanComunidad
);

public record ActualizarConfiguracionComunidadRequest(
    [Required][Range(0, 365)] int DiasGraciaMoroso,
    [MaxLength(34)] string? IbanComunidad
);

public record MorosoResumenResponse(
    Guid PropietarioId,
    string NombrePropietario,
    decimal TotalAdeudado,
    List<PagoComunidadResponse> Pagos
);
