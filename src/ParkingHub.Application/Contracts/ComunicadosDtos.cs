namespace ParkingHub.Application.Contracts;

public record CrearComunicadoRequest(string Titulo, string Cuerpo, string Tipo, string Destinatarios);

public record ComunicadoResumenResponse(
    Guid Id,
    string Titulo,
    string Tipo,
    string Destinatarios,
    DateTime PublicadoEn,
    bool Leido);

public record ComunicadoDetalleResponse(
    Guid Id,
    string Titulo,
    string Cuerpo,
    string Tipo,
    string Destinatarios,
    string AutorId,
    DateTime PublicadoEn,
    int TotalDestinatarios,
    int TotalLecturas);
