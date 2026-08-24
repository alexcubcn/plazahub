using System.ComponentModel.DataAnnotations;

namespace ParkingHub.Application.Contracts;

public record CreateContactoRequest(
    [Required] string Nombre,
    [Required][EmailAddress] string Email,
    [Required] string Telefono,
    string? Mensaje);

public record UpdateContactoEstadoRequest([Required] string Estado);

public record ContactoInteresCompraResponse(
    Guid Id,
    Guid AnuncioVentaId,
    string Nombre,
    string Email,
    string Telefono,
    string? Mensaje,
    string Estado,
    DateTime CreatedAt);
