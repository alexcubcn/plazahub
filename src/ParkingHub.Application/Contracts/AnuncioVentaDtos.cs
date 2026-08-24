using System.ComponentModel.DataAnnotations;

namespace ParkingHub.Application.Contracts;

public record UpdateAnuncioVentaRequest(
    decimal? PrecioVenta,
    [Required] string VisibilidadPrecio,
    [MaxLength(2000)] string? DescripcionVenta
);

public record AnuncioVentaResponse(
    Guid Id,
    Guid PlazaId,
    decimal? PrecioVenta,
    string VisibilidadPrecio,
    string? DescripcionVenta,
    string Estado,
    DateTime CreatedAt,
    DateTime UpdatedAt
);
