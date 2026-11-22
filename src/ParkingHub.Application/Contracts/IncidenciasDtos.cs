namespace ParkingHub.Application.Contracts;

public record CrearComentarioRequest(string Texto);

public record CrearIncidenciaRequest(
    string Titulo,
    string Descripcion,
    string Categoria,
    string Urgencia,
    string? Zona = null);

public record ActualizarIncidenciaRequest(
    string? Estado,
    string? AsignadaAId,
    string? MotivoResolucion);

public record IncidenciaListItemDto(
    Guid Id,
    string Titulo,
    string Categoria,
    string Urgencia,
    string Estado,
    DateTime CreadaEn,
    int TotalAdjuntos,
    string ReportadaPor = "",
    string? MotivoResolucion = null,
    DateTime? FechaResolucion = null,
    string? CerradoPorNombre = null,
    string? Zona = null);

public record AdjuntoIncidenciaDto(
    Guid Id,
    string NombreFicheroOriginal,
    long TamanioBytes,
    DateTime SubidoEn);

public record ComentarioDto(
    Guid Id,
    string AutorId,
    string Texto,
    DateTime CreadoEn);

public record IncidenciaDetalleDto(
    Guid Id,
    string Titulo,
    string Descripcion,
    string Categoria,
    string Urgencia,
    string Estado,
    string AutorId,
    string? AsignadaAId,
    DateTime CreadaEn,
    IEnumerable<AdjuntoIncidenciaDto> Adjuntos,
    IEnumerable<ComentarioDto>? ComentariosInternos,
    string? MotivoResolucion = null,
    DateTime? FechaResolucion = null,
    string? CerradoPorNombre = null,
    string? Zona = null);
