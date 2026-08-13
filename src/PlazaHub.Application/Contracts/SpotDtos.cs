using System.ComponentModel.DataAnnotations;

namespace PlazaHub.Application.Contracts;

public record CreateSpotRequest(
    [Required] Guid PropietarioId,
    [Required, MaxLength(20)] string NumeroPlaza,
    bool FlexHabilitada = false,
    bool DelegadaAGestor = false
);

public record UpdateSpotEstadoRequest(
    [Required] string Estado,
    // Campos de AnuncioVenta, requeridos solo cuando Estado = EN_VENTA
    decimal? PrecioVenta,
    string? VisibilidadPrecio,
    string? DescripcionVenta
);

public record UpdateDelegacionRequest(
    bool DelegadaAGestor
);

public record SpotResponse(
    Guid Id,
    Guid ParkingId,
    Guid PropietarioId,
    string NombrePropietario,
    string NumeroPlaza,
    string Estado,
    bool FlexHabilitada,
    bool DelegadaAGestor,
    CaracteristicasResponse? Caracteristicas,
    List<FotoResponse> Fotos,
    DateTime CreatedAt,
    DateTime UpdatedAt
);

public record SpotSummaryResponse(
    Guid Id,
    string NumeroPlaza,
    string Estado,
    bool FlexHabilitada,
    bool DelegadaAGestor,
    Guid PropietarioId,
    string NombrePropietario,
    DateTime CreatedAt
);
