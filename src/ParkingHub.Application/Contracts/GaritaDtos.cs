using System.ComponentModel.DataAnnotations;

namespace ParkingHub.Application.Contracts;

public record FranjaGaritaDto(
    Guid Id,
    string HoraInicio,
    string HoraFin,
    int NumVisitas = 0
);

public record DiaGaritaDto(
    Guid Id,
    string Fecha,
    List<FranjaGaritaDto> Franjas,
    bool Habilitado = true
);

public record CrearFranjaRequest(
    [Required] string HoraInicio,
    [Required] string HoraFin
);

public record CrearDiaGaritaRequest(
    [Required] string Fecha,
    [Required][MinLength(1)] List<CrearFranjaRequest> Franjas
);

public record ActualizarFranjasRequest(
    [Required][MinLength(1)] List<CrearFranjaRequest> Franjas
);

public record DisponibilidadGaritaDto(
    List<DiaGaritaDto> Dias,
    int MaxDiasAntelacion
);

public record VisitaGaritaDto(
    Guid Id,
    Guid FranjaGaritaId,
    string Fecha,
    string HoraInicio,
    string HoraFin,
    string Estado,
    string? Nota,
    string InquilinoId,
    string? InquilinoNombre,
    Guid? PagoAlquilerId,
    string? EstadoPago,
    DateTime CreadaEn
);

public record CrearVisitaGaritaRequest(
    [Required] Guid FranjaGaritaId,
    [MaxLength(500)] string? Nota,
    Guid? PagoAlquilerId
);
