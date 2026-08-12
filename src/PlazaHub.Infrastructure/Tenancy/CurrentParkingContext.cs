using PlazaHub.Application.Contracts;

namespace PlazaHub.Infrastructure.Tenancy;

public class CurrentParkingContext : ICurrentParkingContext
{
    public Guid? ParkingId { get; set; }
    public string? Slug { get; set; }
}
