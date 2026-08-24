using System.ComponentModel.DataAnnotations;

namespace ParkingHub.Application.Contracts;

public record CreatePropietarioRequest(
    [Required, MaxLength(200)] string NombreCompleto,
    [Required, MaxLength(20)]  string Nif,
    [Required, MaxLength(30)]  string Telefono,
    [Required, EmailAddress, MaxLength(256)] string Email,
    [MaxLength(34)]  string? Iban,
    [MaxLength(500)] string? Direccion,
    string? Notas
);

public record UpdatePropietarioRequest(
    [Required, MaxLength(200)] string NombreCompleto,
    [Required, MaxLength(20)]  string Nif,
    [Required, MaxLength(30)]  string Telefono,
    [Required, EmailAddress, MaxLength(256)] string Email,
    [MaxLength(34)]  string? Iban,
    [MaxLength(500)] string? Direccion,
    string? Notas
);

public record UpdatePropietarioMeRequest(
    [Required, MaxLength(30)]  string Telefono,
    [MaxLength(34)]  string? Iban,
    [MaxLength(500)] string? Direccion
);

public record PropietarioResponse(
    Guid Id,
    Guid ParkingId,
    string? UserId,
    string NombreCompleto,
    string Nif,
    string Telefono,
    string Email,
    string? Iban,
    string? Direccion,
    string? Notas,
    int NumPlazas,
    bool TieneCuenta,
    DateTime CreatedAt,
    DateTime UpdatedAt
);

public record PropietarioSummaryResponse(
    Guid Id,
    string NombreCompleto,
    string Nif,
    string Email,
    string Telefono,
    int NumPlazas,
    bool TieneCuenta
);
