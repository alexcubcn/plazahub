using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ParkingHub.Application.Contracts;
using ParkingHub.Domain.Community;
using ParkingHub.Infrastructure.Auth;
using ParkingHub.Infrastructure.Persistence;

namespace ParkingHub.Infrastructure.Community;

public class ReunionesService(AppDbContext db, UserManager<ApplicationUser> userManager, IEmailService emailService)
{
    public async Task<Reunion> CrearAsync(Guid parkingId, string creadaPorId, string titulo, string? descripcion, DateTime fechaHora, string lugar, string modalidad, CancellationToken ct)
    {
        var reunion = new Reunion(Guid.NewGuid())
        {
            ParkingId = parkingId,
            CreadaPorId = creadaPorId,
            Titulo = titulo,
            Descripcion = descripcion,
            FechaHora = fechaHora,
            Lugar = lugar,
            Modalidad = modalidad,
            Estado = EstadoReunion.Convocada
        };

        db.Reuniones.Add(reunion);
        await db.SaveChangesAsync(ct);

        await NotificarPropietariosAsync(reunion, $"Convocatoria de reunión: {titulo}",
            $"<h2>Convocatoria de Reunión</h2><p><strong>Fecha:</strong> {fechaHora:dd/MM/yyyy HH:mm}</p><p><strong>Lugar:</strong> {lugar}</p><p><strong>Orden del día:</strong> {descripcion ?? "—"}</p>", ct);

        return reunion;
    }

    public async Task ConfirmarAsistenciaAsync(Guid reunionId, string userId, string estado, CancellationToken ct)
    {
        var asistencia = await db.AsistenciasReunion
            .FirstOrDefaultAsync(a => a.ReunionId == reunionId && a.PropietarioUserId == userId, ct);

        if (asistencia is null)
        {
            asistencia = new AsistenciaReunion(Guid.NewGuid())
            {
                ReunionId = reunionId,
                PropietarioUserId = userId,
                Estado = estado
            };
            db.AsistenciasReunion.Add(asistencia);
        }
        else
        {
            asistencia.Estado = estado;
        }

        await db.SaveChangesAsync(ct);
    }

    public async Task<Reunion?> PublicarActaAsync(Guid reunionId, Guid parkingId, string acta, CancellationToken ct)
    {
        var reunion = await db.Reuniones
            .FirstOrDefaultAsync(r => r.Id == reunionId && r.ParkingId == parkingId, ct);

        if (reunion is null) return null;

        reunion.Acta = acta;
        reunion.Estado = EstadoReunion.Celebrada;
        await db.SaveChangesAsync(ct);

        await NotificarPropietariosAsync(reunion, $"Acta publicada: {reunion.Titulo}",
            $"<h2>Acta de Reunión disponible</h2><p>El acta de la reunión <strong>{reunion.Titulo}</strong> ha sido publicada.</p><p>{acta}</p>", ct);

        return reunion;
    }

    public async Task<Reunion?> CancelarAsync(Guid reunionId, Guid parkingId, CancellationToken ct)
    {
        var reunion = await db.Reuniones
            .Include(r => r.Asistencias)
            .FirstOrDefaultAsync(r => r.Id == reunionId && r.ParkingId == parkingId, ct);

        if (reunion is null) return null;

        reunion.Estado = EstadoReunion.Cancelada;
        await db.SaveChangesAsync(ct);

        var confirmadosIds = reunion.Asistencias
            .Where(a => a.Estado == EstadoAsistencia.Confirmada)
            .Select(a => a.PropietarioUserId)
            .ToHashSet();

        if (confirmadosIds.Any())
        {
            var users = await userManager.Users
                .Where(u => confirmadosIds.Contains(u.Id))
                .ToListAsync(ct);

            var mensajes = users
                .Where(u => !string.IsNullOrEmpty(u.Email))
                .Select(u => new EmailMessage(
                    To: [u.Email!],
                    Subject: $"[ParkingHub] Reunión cancelada: {reunion.Titulo}",
                    HtmlBody: $"<h2>Reunión cancelada</h2><p>La reunión <strong>{reunion.Titulo}</strong> prevista para el {reunion.FechaHora:dd/MM/yyyy HH:mm} ha sido cancelada.</p>"));

            await emailService.SendBulkAsync(mensajes, ct);
        }

        return reunion;
    }

    public async Task<List<(Reunion Reunion, string MiAsistencia)>> GetListadoAsync(Guid parkingId, string userId, CancellationToken ct)
    {
        var reuniones = await db.Reuniones
            .AsNoTracking()
            .Where(r => r.ParkingId == parkingId)
            .OrderByDescending(r => r.FechaHora)
            .ToListAsync(ct);

        var asistencias = await db.AsistenciasReunion
            .Where(a => a.PropietarioUserId == userId && reuniones.Select(r => r.Id).Contains(a.ReunionId))
            .ToDictionaryAsync(a => a.ReunionId, a => a.Estado, ct);

        return reuniones
            .Select(r => (r, asistencias.GetValueOrDefault(r.Id, EstadoAsistencia.Pendiente)))
            .ToList();
    }

    public async Task<(Reunion? Reunion, string MiAsistencia)> GetDetalleAsync(Guid reunionId, Guid parkingId, string userId, CancellationToken ct)
    {
        var reunion = await db.Reuniones
            .AsNoTracking()
            .FirstOrDefaultAsync(r => r.Id == reunionId && r.ParkingId == parkingId, ct);

        if (reunion is null) return (null, EstadoAsistencia.Pendiente);

        var asistencia = await db.AsistenciasReunion
            .AsNoTracking()
            .FirstOrDefaultAsync(a => a.ReunionId == reunionId && a.PropietarioUserId == userId, ct);

        return (reunion, asistencia?.Estado ?? EstadoAsistencia.Pendiente);
    }

    private async Task NotificarPropietariosAsync(Reunion reunion, string asunto, string htmlBody, CancellationToken ct)
    {
        var propietarios = await userManager.Users
            .Where(u => u.ParkingId == reunion.ParkingId)
            .ToListAsync(ct);

        var destinatarios = new List<ApplicationUser>();
        foreach (var u in propietarios)
            if (await userManager.IsInRoleAsync(u, "PROPIETARIO"))
                destinatarios.Add(u);

        if (!destinatarios.Any()) return;

        var mensajes = destinatarios
            .Where(u => !string.IsNullOrEmpty(u.Email))
            .Select(u => new EmailMessage(To: [u.Email!], Subject: asunto, HtmlBody: htmlBody));

        await emailService.SendBulkAsync(mensajes, ct);
    }
}
