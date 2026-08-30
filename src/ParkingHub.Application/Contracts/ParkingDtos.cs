using System.ComponentModel.DataAnnotations;

namespace ParkingHub.Application.Contracts;

public record CreateParkingRequest(
    [Required] string Slug,
    string? DominioCustom,
    [Required] string Plan,
    [Required] string AdminEmail
);

public record ParkingResponse(
    Guid Id,
    string Slug,
    string? DominioCustom,
    string Plan,
    string Estado,
    string? AdminEmail,
    bool AdminInvitacionPendiente,
    string[] ModulosActivos,
    DateTime CreatedAt,
    DateTime UpdatedAt
);

public record UpdateParkingEstadoRequest([Required] string Estado);

public record ParkingCurrentResponse(
    Guid Id,
    string Slug,
    string[] ModulosActivos,
    int[] Plantas,
    decimal? AlturaMaximaMetros,
    decimal? AnchoMaximoMetros,
    string? PrefijoPlaza,
    string? SeparadorPlaza,
    int DigitosPlaza
);

public record UpdateParkingFisicaRequest(
    decimal? AlturaMaximaMetros,
    decimal? AnchoMaximoMetros,
    List<int>? Plantas,
    string? PrefijoPlaza,
    string? SeparadorPlaza,
    int? DigitosPlaza
);
