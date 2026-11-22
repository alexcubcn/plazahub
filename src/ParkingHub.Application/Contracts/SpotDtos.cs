using System.ComponentModel.DataAnnotations;

namespace ParkingHub.Application.Contracts;

// DTO aplanado para el catálogo público (AllowAnonymous).
// Incluye características físicas y, para plazas EN_VENTA, los datos del anuncio inline.
public record SpotCatalogoResponse(
    Guid Id,
    string Numero,
    string Estado,
    int? Planta,
    int? LargoCm,
    int? AnchoCm,
    int? AltoCm,
    string[] TiposVehiculo,
    string? TipoAcceso,
    string? Descripcion,
    string? FotoUrl,
    string[] Fotos,
    decimal? PrecioVenta,
    string? VisibilidadPrecio,
    Guid? AnuncioId
);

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

public record AssignOwnerRequest(
    [Required] Guid PropietarioId
);

public record BulkPreviewResponse(
    List<string> NumerosACrear,
    List<string> Colisiones
);

public record BulkCreateRequest(
    [Required, Range(1, 10000)] int Desde,
    [Required, Range(1, 10000)] int Hasta,
    int? Planta
);

public record SpotResponse(
    Guid Id,
    Guid ParkingId,
    Guid? PropietarioId,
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
    Guid? PropietarioId,
    string NombrePropietario,
    DateTime CreatedAt,
    string? InquilinoId = null,
    string? NombreInquilino = null,
    int? Planta = null,
    int? LargoCm = null,
    int? AnchoCm = null,
    List<string>? TiposVehiculo = null
);
