using System.ComponentModel.DataAnnotations;

namespace ParkingHub.Application.Contracts;

public record TransferenciaRequest(
    Guid? NuevoPropietarioId,
    NuevoPropietarioData? NuevoPropietario,
    Guid? ContactoInteresId);

public record NuevoPropietarioData(
    [Required] string NombreCompleto,
    [Required] string Nif,
    [Required] string Telefono,
    [Required][EmailAddress] string Email,
    string? Iban,
    string? Direccion);

public record TransferenciaResponse(
    Guid PlazaId,
    Guid NuevoPropietarioId,
    Guid AnuncioVentaId,
    string AnuncioEstado,
    string PlazaEstado);
