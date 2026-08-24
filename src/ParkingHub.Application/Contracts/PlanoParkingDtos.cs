using System.ComponentModel.DataAnnotations;

namespace ParkingHub.Application.Contracts;

public record CreatePlanoRequest(
    int Planta,
    [Required, Url, MaxLength(2000)] string UrlImagen
);

public record PlanoResponse(
    Guid Id,
    Guid ParkingId,
    int Planta,
    string UrlImagen,
    string SubidoPorId,
    DateTime CreatedAt
);
