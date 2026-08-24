using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ParkingHub.Application.Contracts;
using ParkingHub.Domain.Community;
using ParkingHub.Infrastructure.Auth;
using ParkingHub.Infrastructure.Persistence;

namespace ParkingHub.Infrastructure.Community;

public class ComunicadosService(AppDbContext db, UserManager<ApplicationUser> userManager, IEmailService emailService)
{
    public async Task<Comunicado> CrearAsync(Guid parkingId, string autorId, string titulo, string cuerpo, string tipo, string destinatarios, CancellationToken ct)
    {
        var comunicado = new Comunicado(Guid.NewGuid())
        {
            ParkingId = parkingId,
            AutorId = autorId,
            Titulo = titulo,
            Cuerpo = cuerpo,
            Tipo = tipo,
            Destinatarios = destinatarios,
            PublicadoEn = DateTime.UtcNow
        };

        db.Comunicados.Add(comunicado);
        await db.SaveChangesAsync(ct);

        await EnviarNotificacionAsync(comunicado, ct);

        return comunicado;
    }

    public async Task MarcarLeidoAsync(Guid comunicadoId, string userId, CancellationToken ct)
    {
        var existe = await db.LecturasComunicado
            .AnyAsync(l => l.ComunicadoId == comunicadoId && l.UserId == userId, ct);

        if (!existe)
        {
            db.LecturasComunicado.Add(new LecturaComunicado(Guid.NewGuid())
            {
                ComunicadoId = comunicadoId,
                UserId = userId,
                FechaLectura = DateTime.UtcNow
            });
            await db.SaveChangesAsync(ct);
        }
    }

    public async Task<List<(Comunicado Comunicado, bool Leido)>> GetListadoAsync(Guid parkingId, string userId, string userRole, CancellationToken ct)
    {
        var query = db.Comunicados
            .AsNoTracking()
            .Where(c => c.ParkingId == parkingId);

        if (userRole == "INQUILINO")
            query = query.Where(c => c.Destinatarios == DestinatariosComunicado.Inquilinos || c.Destinatarios == DestinatariosComunicado.Todos);
        else if (userRole == "PROPIETARIO")
            query = query.Where(c => c.Destinatarios == DestinatariosComunicado.Propietarios || c.Destinatarios == DestinatariosComunicado.Todos);

        var comunicados = await query
            .OrderByDescending(c => c.PublicadoEn)
            .ToListAsync(ct);

        var leidosIds = await db.LecturasComunicado
            .Where(l => l.UserId == userId && comunicados.Select(c => c.Id).Contains(l.ComunicadoId))
            .Select(l => l.ComunicadoId)
            .ToListAsync(ct);

        return comunicados
            .OrderBy(c => leidosIds.Contains(c.Id))
            .ThenByDescending(c => c.PublicadoEn)
            .Select(c => (c, leidosIds.Contains(c.Id)))
            .ToList();
    }

    public async Task<(Comunicado? Comunicado, int TotalDestinatarios, int TotalLecturas)> GetDetalleAsync(Guid comunicadoId, Guid parkingId, CancellationToken ct)
    {
        var comunicado = await db.Comunicados
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == comunicadoId && c.ParkingId == parkingId, ct);

        if (comunicado is null)
            return (null, 0, 0);

        var totalLecturas = await db.LecturasComunicado.CountAsync(l => l.ComunicadoId == comunicadoId, ct);

        var totalDestinatarios = comunicado.Destinatarios switch
        {
            DestinatariosComunicado.Todos => await ContarDestinatariosAsync(parkingId, null, ct),
            DestinatariosComunicado.Propietarios => await ContarDestinatariosAsync(parkingId, "PROPIETARIO", ct),
            DestinatariosComunicado.Inquilinos => await ContarDestinatariosAsync(parkingId, "INQUILINO", ct),
            _ => 0
        };

        return (comunicado, totalDestinatarios, totalLecturas);
    }

    private async Task<int> ContarDestinatariosAsync(Guid parkingId, string? rol, CancellationToken ct)
    {
        var users = await userManager.Users
            .Where(u => u.ParkingId == parkingId)
            .ToListAsync(ct);

        if (rol is null) return users.Count;

        var count = 0;
        foreach (var u in users)
            if (await userManager.IsInRoleAsync(u, rol))
                count++;
        return count;
    }

    private async Task EnviarNotificacionAsync(Comunicado comunicado, CancellationToken ct)
    {
        var users = await userManager.Users
            .Where(u => u.ParkingId == comunicado.ParkingId)
            .ToListAsync(ct);

        var destinatarios = new List<ApplicationUser>();
        foreach (var u in users)
        {
            var roles = await userManager.GetRolesAsync(u);
            bool esDestinatario = comunicado.Destinatarios switch
            {
                DestinatariosComunicado.Todos => roles.Contains("PROPIETARIO") || roles.Contains("INQUILINO"),
                DestinatariosComunicado.Propietarios => roles.Contains("PROPIETARIO"),
                DestinatariosComunicado.Inquilinos => roles.Contains("INQUILINO"),
                _ => false
            };
            if (esDestinatario) destinatarios.Add(u);
        }

        if (!destinatarios.Any()) return;

        var mensajes = destinatarios
            .Where(u => !string.IsNullOrEmpty(u.Email))
            .Select(u => new EmailMessage(
                To: [u.Email!],
                Subject: $"[ParkingHub] {comunicado.Titulo}",
                HtmlBody: $"<h2>{comunicado.Titulo}</h2>{comunicado.Cuerpo}"));

        await emailService.SendBulkAsync(mensajes, ct);
    }
}
