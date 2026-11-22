namespace ParkingHub.Application.Contracts;

public record DocumentoResumenResponse(
    Guid Id,
    string Nombre,
    string Tipo,
    string? Descripcion,
    bool VisibleParaInquilinos,
    Guid? VersionVigenteId);

public record VersionDocumentoResponse(
    Guid Id,
    int NumeroVersion,
    string NombreFicheroOriginal,
    long TamanioBytes,
    string SubidoPorId,
    DateTime SubidoEn);
