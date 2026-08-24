namespace ParkingHub.Application.Contracts;

public record CrearReunionRequest(string Titulo, string? Descripcion, DateTime FechaHora, string Lugar, string Modalidad);

public record ReunionResumenResponse(
    Guid Id,
    string Titulo,
    DateTime FechaHora,
    string Lugar,
    string Modalidad,
    string Estado,
    string MiAsistencia);

public record ReunionDetalleResponse(
    Guid Id,
    string Titulo,
    string? Descripcion,
    DateTime FechaHora,
    string Lugar,
    string Modalidad,
    string Estado,
    string? Acta,
    string MiAsistencia);

public record ConfirmarAsistenciaRequest(string Estado);

public record PublicarActaRequest(string Acta);
