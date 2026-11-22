using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ParkingHub.Application.Contracts;
using ParkingHub.Domain.Community;
using ParkingHub.Infrastructure.Auth;
using ParkingHub.Infrastructure.Persistence;

namespace ParkingHub.Infrastructure.Community;

public class SugerenciasService(
    AppDbContext db,
    UserManager<ApplicationUser> userManager,
    IEmailService emailService)
{
    public async Task<SugerenciaQueja> CrearAsync(
        Guid parkingId,
        string autorId,
        CrearSugerenciaRequest request,
        CancellationToken ct)
    {
        var sugerencia = new SugerenciaQueja(Guid.NewGuid())
        {
            ParkingId = parkingId,
            Tipo = request.Tipo,
            Contenido = request.Contenido,
            Anonima = request.Anonima,
            AutorId = request.Anonima ? null : autorId,
            Estado = EstadoSugerencia.Recibida,
            CreadaEn = DateTime.UtcNow
        };

        db.SugerenciasQuejas.Add(sugerencia);
        await db.SaveChangesAsync(ct);

        await NotificarGestoresAsync(sugerencia, ct);

        return sugerencia;
    }

    public async Task<SugerenciaQueja?> ActualizarAsync(
        Guid sugerenciaId,
        Guid parkingId,
        ActualizarSugerenciaRequest request,
        CancellationToken ct)
    {
        var sugerencia = await db.SugerenciasQuejas
            .FirstOrDefaultAsync(s => s.Id == sugerenciaId && s.ParkingId == parkingId, ct);

        if (sugerencia is null) return null;

        if (request.Estado is not null) sugerencia.Estado = request.Estado;
        if (request.NotaRespuesta is not null) sugerencia.NotaRespuesta = request.NotaRespuesta;

        await db.SaveChangesAsync(ct);
        return sugerencia;
    }

    public async Task<List<SugerenciaQueja>> GetListadoAsync(
        Guid parkingId,
        string userId,
        bool esGestor,
        string? tipoFiltro,
        string? estadoFiltro,
        CancellationToken ct)
    {
        var query = db.SugerenciasQuejas
            .AsNoTracking()
            .Where(s => s.ParkingId == parkingId);

        if (!esGestor)
            query = query.Where(s => s.AutorId == userId);

        if (tipoFiltro is not null)
            query = query.Where(s => s.Tipo == tipoFiltro);

        if (estadoFiltro is not null)
            query = query.Where(s => s.Estado == estadoFiltro);

        return await query.OrderByDescending(s => s.CreadaEn).ToListAsync(ct);
    }

    public async Task<SugerenciaQueja?> GetDetalleAsync(
        Guid sugerenciaId,
        Guid parkingId,
        string userId,
        bool esGestor,
        CancellationToken ct)
    {
        var sugerencia = await db.SugerenciasQuejas
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == sugerenciaId && s.ParkingId == parkingId, ct);

        if (sugerencia is null) return null;

        if (!esGestor && sugerencia.AutorId != userId) return null;

        return sugerencia;
    }

    private async Task NotificarGestoresAsync(SugerenciaQueja sugerencia, CancellationToken ct)
    {
        try
        {
            var gestores = await userManager.Users
                .Where(u => u.ParkingId == sugerencia.ParkingId)
                .ToListAsync(ct);

            var destinatarios = new List<ApplicationUser>();
            foreach (var u in gestores)
                if (await userManager.IsInRoleAsync(u, "ADMIN") || await userManager.IsInRoleAsync(u, "GESTOR"))
                    destinatarios.Add(u);

            if (!destinatarios.Any()) return;

            var remitente = sugerencia.Anonima ? "remitente anónimo" : "un usuario del parking";
            var asunto = $"[ParkingHub] Nueva {sugerencia.Tipo.ToLower()} de {remitente}";
            var htmlBody = $"""
                <h2>Nueva {sugerencia.Tipo.ToLower()} recibida</h2>
                <p><strong>Tipo:</strong> {sugerencia.Tipo}</p>
                <p><strong>Remitente:</strong> {remitente}</p>
                <p><strong>Contenido:</strong> {sugerencia.Contenido[..Math.Min(300, sugerencia.Contenido.Length)]}…</p>
                """;

            var mensajes = destinatarios
                .Where(u => !string.IsNullOrEmpty(u.Email))
                .Select(u => new EmailMessage(To: [u.Email!], Subject: asunto, HtmlBody: htmlBody));

            await emailService.SendBulkAsync(mensajes, ct);
        }
        catch
        {
            // notificación no bloquea la operación
        }
    }
}
