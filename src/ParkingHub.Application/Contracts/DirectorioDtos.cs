namespace ParkingHub.Application.Contracts;

public record CrearContactoRequest(string Nombre, string Telefono, string Categoria, string? Descripcion, string? Email, int Orden);

public record ActualizarContactoRequest(string Nombre, string Telefono, string Categoria, string? Descripcion, string? Email, int Orden);

public record CambiarActivoContactoRequest(bool Activo);

public record ContactoResponse(
    Guid Id,
    string Nombre,
    string Telefono,
    string Categoria,
    string? Descripcion,
    string? Email,
    int Orden,
    bool Activo);
