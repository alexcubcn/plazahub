using System.ComponentModel.DataAnnotations;

namespace ParkingHub.Application.Contracts;

public record CreateFotoRequest(
    [Required, Url, MaxLength(2000)] string Url,
    [MaxLength(500)] string? Descripcion,
    int? Orden
);

public record ReordenarFotosRequest(
    List<FotoOrdenItem> Items
);

public record FotoOrdenItem(Guid Id, int Orden);

public record FotoResponse(
    Guid Id,
    Guid PlazaId,
    string Url,
    string? Descripcion,
    int Orden,
    DateTime CreatedAt
);
