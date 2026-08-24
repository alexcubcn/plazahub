using System.ComponentModel.DataAnnotations;

namespace ParkingHub.Application.Contracts;

public record CrearPagoRequest(
    [Required] Guid ContratoId,
    [Required][RegularExpression(@"^\d{4}-(0[1-9]|1[0-2])$", ErrorMessage = "El periodo debe tener formato YYYY-MM.")] string Periodo,
    [MaxLength(1000)] string? Notas
);

public record ActualizarEstadoPagoRequest(
    [Required] string Estado
);

public record ActualizarMetodoPagoRequest(
    [Required] string MetodoPagoConfigurado
);

public record PagoAlquilerResponse(
    Guid Id,
    Guid ParkingId,
    Guid ContratoId,
    string InquilinoId,
    string NombreInquilino,
    string NumeroPlaza,
    string Periodo,
    decimal Monto,
    string Metodo,
    string Estado,
    DateTime? FechaPago,
    string? Notas,
    DateTime CreatedAt
);
