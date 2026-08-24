namespace ParkingHub.Application.Contracts;

public record UpdateCaracteristicasRequest(
    int? LargoCm,
    int? AnchoCm,
    int? AltoCm,
    string? TiposVehiculoAceptados,
    string? TipoAcceso,
    int? Planta,
    string? DescripcionAdicional,
    string? IndicacionesUbicacion,
    decimal? PlanoCoordenadasX,
    decimal? PlanoCoordenadasY
);

public record CaracteristicasResponse(
    Guid PlazaId,
    int? LargoCm,
    int? AnchoCm,
    int? AltoCm,
    string? TiposVehiculoAceptados,
    string? TipoAcceso,
    int? Planta,
    string? DescripcionAdicional,
    string? IndicacionesUbicacion,
    string? IndicacionesActualizadasPorId,
    decimal? PlanoCoordenadasX,
    decimal? PlanoCoordenadasY
);
