namespace ParkingHub.Application.Contracts;

public record CrearSugerenciaRequest(
    string Tipo,
    string Contenido,
    bool Anonima = false);

public record ActualizarSugerenciaRequest(
    string? Estado,
    string? NotaRespuesta);

public record SugerenciaListItemDto(
    Guid Id,
    string Tipo,
    string Estado,
    string? AutorId,
    bool Anonima,
    DateTime CreadaEn);

public record SugerenciaDetalleDto(
    Guid Id,
    string Tipo,
    string Contenido,
    string Estado,
    string? AutorId,
    bool Anonima,
    string? NotaRespuesta,
    DateTime CreadaEn);
