using ParkingHub.Application.Contracts;

namespace ParkingHub.Infrastructure.Tenancy;

public class CurrentParkingContext : ICurrentParkingContext
{
    public Guid? ParkingId { get; set; }
    public string? Slug { get; set; }
}
