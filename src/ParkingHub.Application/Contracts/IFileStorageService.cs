namespace ParkingHub.Application.Contracts;

public interface IFileStorageService
{
    Task<string> SaveAsync(Stream stream, string parkingSlug, string subfolder, string filename, CancellationToken ct = default);
    Task DeleteAsync(string rutaRelativa, CancellationToken ct = default);
    string GetFullPath(string rutaRelativa);
}
