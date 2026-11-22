using Microsoft.EntityFrameworkCore;
using ParkingHub.Application.Contracts;
using ParkingHub.Domain.Community;
using ParkingHub.Infrastructure.Persistence;

namespace ParkingHub.Infrastructure.Community;

public class DocumentosService(AppDbContext db, IFileStorageService fileStorage)
{
    public async Task<DocumentoComunidad> CrearAsync(
        Guid parkingId, string subidoPorId, string nombre, string tipo, string? descripcion,
        bool visibleParaInquilinos,
        Stream stream, string nombreOriginal, long tamanioBytes, string parkingSlug, CancellationToken ct)
    {
        var ext = Path.GetExtension(nombreOriginal);
        var filename = $"{Guid.NewGuid()}{ext}";
        var ruta = await fileStorage.SaveAsync(stream, parkingSlug, "documentos", filename, ct);

        var documento = new DocumentoComunidad(Guid.NewGuid())
        {
            ParkingId = parkingId,
            Nombre = nombre,
            Tipo = tipo,
            Descripcion = descripcion,
            VisibleParaInquilinos = visibleParaInquilinos
        };

        var version = new VersionDocumento(Guid.NewGuid())
        {
            DocumentoId = documento.Id,
            NumeroVersion = 1,
            RutaFichero = ruta,
            NombreFicheroOriginal = nombreOriginal,
            TamanioBytes = tamanioBytes,
            SubidoPorId = subidoPorId,
            SubidoEn = DateTime.UtcNow
        };

        documento.VersionVigenteId = version.Id;

        db.DocumentosComunidad.Add(documento);
        db.VersionesDocumento.Add(version);
        await db.SaveChangesAsync(ct);

        return documento;
    }

    public async Task<DocumentoComunidad?> ActualizarVisibilidadAsync(
        Guid documentoId, Guid parkingId, bool visibleParaInquilinos, CancellationToken ct)
    {
        var documento = await db.DocumentosComunidad
            .FirstOrDefaultAsync(d => d.Id == documentoId && d.ParkingId == parkingId, ct);

        if (documento is null) return null;

        documento.VisibleParaInquilinos = visibleParaInquilinos;
        await db.SaveChangesAsync(ct);
        return documento;
    }

    public async Task<VersionDocumento?> SubirVersionAsync(
        Guid documentoId, Guid parkingId, string subidoPorId,
        Stream stream, string nombreOriginal, long tamanioBytes, string parkingSlug, CancellationToken ct)
    {
        var documento = await db.DocumentosComunidad
            .Include(d => d.Versiones)
            .FirstOrDefaultAsync(d => d.Id == documentoId && d.ParkingId == parkingId, ct);

        if (documento is null) return null;

        var ext = Path.GetExtension(nombreOriginal);
        var filename = $"{Guid.NewGuid()}{ext}";
        var ruta = await fileStorage.SaveAsync(stream, parkingSlug, "documentos", filename, ct);

        var siguienteNumero = documento.Versiones.Any() ? documento.Versiones.Max(v => v.NumeroVersion) + 1 : 1;

        var version = new VersionDocumento(Guid.NewGuid())
        {
            DocumentoId = documentoId,
            NumeroVersion = siguienteNumero,
            RutaFichero = ruta,
            NombreFicheroOriginal = nombreOriginal,
            TamanioBytes = tamanioBytes,
            SubidoPorId = subidoPorId,
            SubidoEn = DateTime.UtcNow
        };

        documento.VersionVigenteId = version.Id;
        db.VersionesDocumento.Add(version);
        await db.SaveChangesAsync(ct);

        return version;
    }

    public async Task<(Stream? Stream, string? NombreOriginal)> GetStreamAsync(
        Guid documentoId, Guid parkingId, bool soloInquilinos, CancellationToken ct)
    {
        var query = db.DocumentosComunidad
            .AsNoTracking()
            .Where(d => d.Id == documentoId && d.ParkingId == parkingId);

        if (soloInquilinos)
            query = query.Where(d => d.VisibleParaInquilinos);

        var documento = await query.FirstOrDefaultAsync(ct);
        if (documento?.VersionVigenteId is null) return (null, null);

        var version = await db.VersionesDocumento
            .AsNoTracking()
            .FirstOrDefaultAsync(v => v.Id == documento.VersionVigenteId, ct);

        if (version is null) return (null, null);

        var fullPath = fileStorage.GetFullPath(version.RutaFichero);
        if (!File.Exists(fullPath)) return (null, null);

        return (File.OpenRead(fullPath), version.NombreFicheroOriginal);
    }

    public async Task<bool> EliminarAsync(Guid documentoId, Guid parkingId, CancellationToken ct)
    {
        var documento = await db.DocumentosComunidad
            .Include(d => d.Versiones)
            .FirstOrDefaultAsync(d => d.Id == documentoId && d.ParkingId == parkingId, ct);

        if (documento is null) return false;

        foreach (var v in documento.Versiones)
            await fileStorage.DeleteAsync(v.RutaFichero, ct);

        db.DocumentosComunidad.Remove(documento);
        await db.SaveChangesAsync(ct);
        return true;
    }

    public async Task<List<VersionDocumento>> GetVersionesAsync(Guid documentoId, Guid parkingId, CancellationToken ct)
    {
        return await db.VersionesDocumento
            .AsNoTracking()
            .Where(v => v.DocumentoId == documentoId && v.Documento.ParkingId == parkingId)
            .OrderByDescending(v => v.NumeroVersion)
            .ToListAsync(ct);
    }

    public async Task<List<DocumentoComunidad>> GetListadoAsync(Guid parkingId, bool soloInquilinos, CancellationToken ct)
    {
        var query = db.DocumentosComunidad
            .AsNoTracking()
            .Where(d => d.ParkingId == parkingId);

        if (soloInquilinos)
            query = query.Where(d => d.VisibleParaInquilinos);

        return await query
            .OrderBy(d => d.Tipo)
            .ThenBy(d => d.Nombre)
            .ToListAsync(ct);
    }
}
