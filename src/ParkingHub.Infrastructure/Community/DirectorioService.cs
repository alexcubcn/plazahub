using Microsoft.EntityFrameworkCore;
using ParkingHub.Domain.Community;
using ParkingHub.Infrastructure.Persistence;

namespace ParkingHub.Infrastructure.Community;

public class DirectorioService(AppDbContext db)
{
    public async Task<DirectorioContacto> CrearAsync(Guid parkingId, string nombre, string telefono, string categoria, string? descripcion, string? email, int orden, CancellationToken ct)
    {
        var contacto = new DirectorioContacto(Guid.NewGuid())
        {
            ParkingId = parkingId,
            Nombre = nombre,
            Telefono = telefono,
            Categoria = categoria,
            Descripcion = descripcion,
            Email = email,
            Orden = orden,
            Activo = true
        };

        db.DirectorioContactos.Add(contacto);
        await db.SaveChangesAsync(ct);

        return contacto;
    }

    public async Task<DirectorioContacto?> ActualizarAsync(Guid id, Guid parkingId, string nombre, string telefono, string categoria, string? descripcion, string? email, int orden, CancellationToken ct)
    {
        var contacto = await db.DirectorioContactos
            .FirstOrDefaultAsync(c => c.Id == id && c.ParkingId == parkingId, ct);

        if (contacto is null) return null;

        contacto.Nombre = nombre;
        contacto.Telefono = telefono;
        contacto.Categoria = categoria;
        contacto.Descripcion = descripcion;
        contacto.Email = email;
        contacto.Orden = orden;

        await db.SaveChangesAsync(ct);
        return contacto;
    }

    public async Task<DirectorioContacto?> CambiarActivoAsync(Guid id, Guid parkingId, bool activo, CancellationToken ct)
    {
        var contacto = await db.DirectorioContactos
            .FirstOrDefaultAsync(c => c.Id == id && c.ParkingId == parkingId, ct);

        if (contacto is null) return null;

        contacto.Activo = activo;
        await db.SaveChangesAsync(ct);

        return contacto;
    }

    public async Task<bool> EliminarAsync(Guid id, Guid parkingId, CancellationToken ct)
    {
        var contacto = await db.DirectorioContactos
            .FirstOrDefaultAsync(c => c.Id == id && c.ParkingId == parkingId, ct);

        if (contacto is null) return false;

        db.DirectorioContactos.Remove(contacto);
        await db.SaveChangesAsync(ct);

        return true;
    }

    public async Task<List<DirectorioContacto>> GetListadoAsync(Guid parkingId, bool incluirInactivos, CancellationToken ct)
    {
        var query = db.DirectorioContactos
            .AsNoTracking()
            .Where(c => c.ParkingId == parkingId);

        if (!incluirInactivos)
            query = query.Where(c => c.Activo);

        return await query
            .OrderBy(c => c.Orden)
            .ThenBy(c => c.Categoria)
            .ToListAsync(ct);
    }
}
