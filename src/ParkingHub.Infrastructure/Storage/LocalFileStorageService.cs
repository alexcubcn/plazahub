using Microsoft.Extensions.Configuration;
using ParkingHub.Application.Contracts;

namespace ParkingHub.Infrastructure.Storage;

public class LocalFileStorageService(IConfiguration configuration) : IFileStorageService
{
    private string BasePath => configuration["FileStorage:BasePath"] ?? "./uploads";

    public async Task<string> SaveAsync(Stream stream, string parkingSlug, string subfolder, string filename, CancellationToken ct = default)
    {
        var dir = Path.Combine(BasePath, parkingSlug, subfolder);
        Directory.CreateDirectory(dir);

        var rutaRelativa = Path.Combine(parkingSlug, subfolder, filename);
        var rutaAbsoluta = Path.Combine(BasePath, rutaRelativa);

        await using var fs = File.Create(rutaAbsoluta);
        await stream.CopyToAsync(fs, ct);

        return rutaRelativa;
    }

    public Task DeleteAsync(string rutaRelativa, CancellationToken ct = default)
    {
        var rutaAbsoluta = Path.Combine(BasePath, rutaRelativa);
        if (File.Exists(rutaAbsoluta))
            File.Delete(rutaAbsoluta);
        return Task.CompletedTask;
    }

    public string GetFullPath(string rutaRelativa) => Path.GetFullPath(Path.Combine(BasePath, rutaRelativa));
}
