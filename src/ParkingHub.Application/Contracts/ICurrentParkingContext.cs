namespace ParkingHub.Application.Contracts;

public interface ICurrentParkingContext
{
    Guid? ParkingId { get; }
    string? Slug { get; }
}
