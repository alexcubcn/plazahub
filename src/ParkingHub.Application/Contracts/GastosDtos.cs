namespace ParkingHub.Application.Contracts;

public record CategoriaGastoResponse(
    Guid Id,
    string Nombre,
    string? Descripcion,
    bool Activa,
    DateTime CreatedAt);

public record CreateCategoriaRequest(
    string Nombre,
    string? Descripcion);

public record UpdateCategoriaRequest(
    string? Nombre,
    string? Descripcion,
    bool? Activa);

public record GastoComunidadResponse(
    Guid Id,
    Guid CategoriaId,
    string CategoriaNombre,
    decimal Importe,
    DateTime Fecha,
    string Descripcion,
    string? Proveedor,
    bool EsRecurrente,
    string? DocumentoUrl,
    string? CreadoPorId,
    string? CreadoPorNombre,
    DateTime CreatedAt);

public record CreateGastoRequest(
    Guid CategoriaId,
    decimal Importe,
    DateTime Fecha,
    string Descripcion,
    string? Proveedor,
    bool EsRecurrente,
    string? DocumentoUrl);

public record UpdateGastoRequest(
    Guid? CategoriaId,
    decimal? Importe,
    DateTime? Fecha,
    string? Descripcion,
    string? Proveedor,
    bool? EsRecurrente,
    string? DocumentoUrl);

public record GastosPorCategoriaItem(
    Guid CategoriaId,
    string Nombre,
    decimal Total,
    decimal Porcentaje);

public record ResumenGastosResponse(
    decimal TotalGastos,
    List<GastosPorCategoriaItem> PorCategoria);
