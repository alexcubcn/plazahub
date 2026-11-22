using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ParkingHub.Application.Contracts;
using ParkingHub.Domain.Garita;
using ParkingHub.Domain.Spots;
using ParkingHub.Infrastructure.Auth;
using ParkingHub.Infrastructure.Persistence;

namespace ParkingHub.Infrastructure.Garita;

public class GaritaService(
    AppDbContext db,
    UserManager<ApplicationUser> userManager,
    IEmailService emailService)
{
    // ── Disponibilidad ──────────────────────────────────────────────────────

    public async Task<DisponibilidadGaritaDto> GetDisponibilidadAsync(
        Guid parkingId,
        bool isGestorOrAdmin,
        CancellationToken ct)
    {
        var hoy = DateOnly.FromDateTime(DateTime.UtcNow);
        var config = await db.ConfiguracionesTurnos
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.ParkingId == parkingId, ct);
        var maxDias = config?.MaxDiasAntelacion ?? 30;
        var limiteDate = hoy.AddDays(maxDias);

        var dias = await db.DiasGarita
            .AsNoTracking()
            .Include(d => d.Franjas)
                .ThenInclude(f => f.Visitas.Where(v => v.Estado == EstadoVisitaGarita.Programada))
            .Where(d => d.ParkingId == parkingId && d.Fecha >= hoy)
            .OrderBy(d => d.Fecha)
            .ToListAsync(ct);

        var dtos = dias.Select(d =>
        {
            var habilitado = d.Fecha <= limiteDate;
            var franjas = d.Franjas
                .OrderBy(f => f.HoraInicio)
                .Select(f => new FranjaGaritaDto(
                    f.Id,
                    f.HoraInicio.ToString("HH:mm"),
                    f.HoraFin.ToString("HH:mm"),
                    f.Visitas.Count))
                .ToList();
            return new DiaGaritaDto(d.Id, d.Fecha.ToString("yyyy-MM-dd"), franjas, habilitado);
        }).ToList();

        return new DisponibilidadGaritaDto(dtos, maxDias);
    }

    // ── CRUD días ───────────────────────────────────────────────────────────

    public async Task<(DiaGarita? dia, string error)> CrearDiaAsync(
        Guid parkingId,
        string creadoPorId,
        bool esAdmin,
        CrearDiaGaritaRequest request,
        CancellationToken ct)
    {
        if (!DateOnly.TryParse(request.Fecha, out var fecha))
            return (null, "Fecha inválida.");

        if (fecha <= DateOnly.FromDateTime(DateTime.UtcNow))
            return (null, "La fecha debe ser futura.");

        var error = ValidarFranjas(request.Franjas);
        if (error is not null) return (null, error);

        var existe = await db.DiasGarita
            .AnyAsync(d => d.ParkingId == parkingId && d.Fecha == fecha, ct);
        if (existe) return (null, "Ya existe un día de disponibilidad para esa fecha.");

        var dia = new DiaGarita(Guid.NewGuid())
        {
            ParkingId = parkingId,
            Fecha = fecha,
            CreadoPorId = creadoPorId,
            CreadoEn = DateTime.UtcNow
        };
        dia.Franjas = request.Franjas.Select(f => new FranjaGarita(Guid.NewGuid())
        {
            DiaGaritaId = dia.Id,
            HoraInicio = TimeOnly.Parse(f.HoraInicio),
            HoraFin = TimeOnly.Parse(f.HoraFin)
        }).ToList();

        db.DiasGarita.Add(dia);
        await db.SaveChangesAsync(ct);

        if (esAdmin)
            await NotificarGestoresCalendarioAsync(parkingId, $"Se ha abierto disponibilidad para el día {fecha:dd/MM/yyyy}.", ct);

        return (dia, string.Empty);
    }

    public async Task<(DiaGarita? dia, string error)> ActualizarFranjasAsync(
        Guid diaId,
        Guid parkingId,
        ActualizarFranjasRequest request,
        bool esAdmin,
        string actualizadoPorId,
        CancellationToken ct)
    {
        var error = ValidarFranjas(request.Franjas);
        if (error is not null) return (null, error);

        var dia = await db.DiasGarita
            .Include(d => d.Franjas)
            .FirstOrDefaultAsync(d => d.Id == diaId && d.ParkingId == parkingId, ct);

        if (dia is null) return (null, "Día no encontrado.");
        if (dia.Fecha <= DateOnly.FromDateTime(DateTime.UtcNow))
            return (null, "No se puede modificar un día ya pasado.");

        db.FranjasGarita.RemoveRange(dia.Franjas);
        dia.Franjas = request.Franjas.Select(f => new FranjaGarita(Guid.NewGuid())
        {
            DiaGaritaId = dia.Id,
            HoraInicio = TimeOnly.Parse(f.HoraInicio),
            HoraFin = TimeOnly.Parse(f.HoraFin)
        }).ToList();

        await db.SaveChangesAsync(ct);

        if (esAdmin)
            await NotificarGestoresCalendarioAsync(parkingId, $"Se ha modificado la disponibilidad del día {dia.Fecha:dd/MM/yyyy}.", ct);

        return (dia, string.Empty);
    }

    public async Task<(bool ok, string error)> EliminarDiaAsync(
        Guid diaId,
        Guid parkingId,
        bool esAdmin,
        CancellationToken ct)
    {
        var dia = await db.DiasGarita
            .Include(d => d.Franjas)
                .ThenInclude(f => f.Visitas)
            .FirstOrDefaultAsync(d => d.Id == diaId && d.ParkingId == parkingId, ct);

        if (dia is null) return (false, "Día no encontrado.");
        if (dia.Fecha <= DateOnly.FromDateTime(DateTime.UtcNow))
            return (false, "No se puede eliminar un día ya pasado.");

        var fecha = dia.Fecha;

        // Cancelar visitas vinculadas
        foreach (var franja in dia.Franjas)
            foreach (var visita in franja.Visitas)
                visita.Estado = EstadoVisitaGarita.Cancelada;

        db.DiasGarita.Remove(dia);
        await db.SaveChangesAsync(ct);

        if (esAdmin)
            await NotificarGestoresCalendarioAsync(parkingId, $"Se ha cancelado la disponibilidad del día {fecha:dd/MM/yyyy}.", ct);

        return (true, string.Empty);
    }

    // ── Visitas ─────────────────────────────────────────────────────────────

    public async Task<(VisitaGarita? visita, string error)> MarcarVisitaAsync(
        Guid parkingId,
        string inquilinoId,
        CrearVisitaGaritaRequest request,
        CancellationToken ct)
    {
        var franja = await db.FranjasGarita
            .Include(f => f.DiaGarita)
            .Include(f => f.Visitas)
            .FirstOrDefaultAsync(f => f.Id == request.FranjaGaritaId && f.DiaGarita.ParkingId == parkingId, ct);

        if (franja is null) return (null, "Franja no encontrada.");

        var hoy = DateOnly.FromDateTime(DateTime.UtcNow);
        if (franja.DiaGarita.Fecha <= hoy)
            return (null, "No se puede marcar visita en un día ya pasado.");

        var config = await db.ConfiguracionesTurnos
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.ParkingId == parkingId, ct);
        var maxDias = config?.MaxDiasAntelacion ?? 30;
        if (franja.DiaGarita.Fecha > hoy.AddDays(maxDias))
            return (null, "La fecha supera el límite de antelación configurado.");

        var duplicada = franja.Visitas.Any(v =>
            v.InquilinoId == inquilinoId && v.Estado == EstadoVisitaGarita.Programada);
        if (duplicada) return (null, "Ya tienes una visita registrada en esta franja.");

        var visita = new VisitaGarita(Guid.NewGuid())
        {
            ParkingId = parkingId,
            FranjaGaritaId = franja.Id,
            InquilinoId = inquilinoId,
            Estado = EstadoVisitaGarita.Programada,
            Nota = request.Nota,
            PagoAlquilerId = request.PagoAlquilerId,
            CreadaEn = DateTime.UtcNow
        };

        db.VisitasGarita.Add(visita);
        await db.SaveChangesAsync(ct);

        await NotificarGestoresVisitaAsync(parkingId, inquilinoId, franja, ct);

        return (visita, string.Empty);
    }

    public async Task<(bool ok, string error)> CancelarVisitaAsync(
        Guid visitaId,
        Guid parkingId,
        string inquilinoId,
        CancellationToken ct)
    {
        var visita = await db.VisitasGarita
            .Include(v => v.FranjaGarita)
                .ThenInclude(f => f.DiaGarita)
            .FirstOrDefaultAsync(v => v.Id == visitaId && v.ParkingId == parkingId, ct);

        if (visita is null) return (false, "Visita no encontrada.");
        if (visita.InquilinoId != inquilinoId) return (false, "No tienes permiso para cancelar esta visita.");
        if (visita.FranjaGarita.DiaGarita.Fecha <= DateOnly.FromDateTime(DateTime.UtcNow))
            return (false, "No se puede cancelar una visita de un día ya pasado.");

        visita.Estado = EstadoVisitaGarita.Cancelada;
        await db.SaveChangesAsync(ct);

        await NotificarGestoresCancelacionAsync(parkingId, inquilinoId, visita.FranjaGarita, ct);

        return (true, string.Empty);
    }

    public async Task<List<VisitaGarita>> GetVisitasAsync(
        Guid parkingId,
        DateOnly? fecha,
        CancellationToken ct)
    {
        var hoy = DateOnly.FromDateTime(DateTime.UtcNow);
        var query = db.VisitasGarita
            .AsNoTracking()
            .Include(v => v.FranjaGarita)
                .ThenInclude(f => f.DiaGarita)
            .Where(v => v.ParkingId == parkingId && v.Estado == EstadoVisitaGarita.Programada);

        query = fecha.HasValue
            ? query.Where(v => v.FranjaGarita.DiaGarita.Fecha == fecha.Value)
            : query.Where(v => v.FranjaGarita.DiaGarita.Fecha >= hoy);

        return await query
            .OrderBy(v => v.FranjaGarita.DiaGarita.Fecha)
            .ThenBy(v => v.FranjaGarita.HoraInicio)
            .ToListAsync(ct);
    }

    public async Task<List<VisitaGarita>> GetMisVisitasAsync(
        Guid parkingId,
        string inquilinoId,
        CancellationToken ct)
    {
        return await db.VisitasGarita
            .AsNoTracking()
            .Include(v => v.FranjaGarita)
                .ThenInclude(f => f.DiaGarita)
            .Where(v => v.ParkingId == parkingId && v.InquilinoId == inquilinoId)
            .OrderByDescending(v => v.FranjaGarita.DiaGarita.Fecha)
            .ToListAsync(ct);
    }

    // ── Notificaciones ──────────────────────────────────────────────────────

    private async Task NotificarGestoresCalendarioAsync(Guid parkingId, string mensaje, CancellationToken ct)
    {
        try
        {
            var gestores = await GetGestoresEmailsAsync(parkingId, ct);
            if (!gestores.Any()) return;

            var asunto = "[ParkingHub] Calendario de garita actualizado";
            var html = $"<p>{mensaje}</p><p>Revisa el calendario en tu portal de gestor.</p>";
            var mensajes = gestores.Select(email => new EmailMessage([email], asunto, html));
            await emailService.SendBulkAsync(mensajes, ct);
        }
        catch { /* notificación no bloquea */ }
    }

    private async Task NotificarGestoresVisitaAsync(
        Guid parkingId,
        string inquilinoId,
        FranjaGarita franja,
        CancellationToken ct)
    {
        try
        {
            var inquilino = await userManager.FindByIdAsync(inquilinoId);
            var nombre = inquilino?.FullName ?? inquilino?.Email ?? "Un inquilino";
            var fecha = franja.DiaGarita.Fecha.ToString("dd/MM/yyyy");
            var hora = $"{franja.HoraInicio:HH:mm}–{franja.HoraFin:HH:mm}";

            var gestores = await GetGestoresEmailsAsync(parkingId, ct);
            if (!gestores.Any()) return;

            var asunto = $"[ParkingHub] Visita programada — {nombre} el {fecha}";
            var html = $"""
                <h3>Nueva visita programada</h3>
                <p><strong>Inquilino:</strong> {nombre}</p>
                <p><strong>Fecha:</strong> {fecha}</p>
                <p><strong>Franja:</strong> {hora}</p>
                """;

            var mensajes = gestores.Select(email => new EmailMessage([email], asunto, html));
            await emailService.SendBulkAsync(mensajes, ct);
        }
        catch { /* notificación no bloquea */ }
    }

    private async Task NotificarGestoresCancelacionAsync(
        Guid parkingId,
        string inquilinoId,
        FranjaGarita franja,
        CancellationToken ct)
    {
        try
        {
            var inquilino = await userManager.FindByIdAsync(inquilinoId);
            var nombre = inquilino?.FullName ?? inquilino?.Email ?? "Un inquilino";
            var fecha = franja.DiaGarita.Fecha.ToString("dd/MM/yyyy");
            var hora = $"{franja.HoraInicio:HH:mm}–{franja.HoraFin:HH:mm}";

            var gestores = await GetGestoresEmailsAsync(parkingId, ct);
            if (!gestores.Any()) return;

            var asunto = $"[ParkingHub] Visita cancelada — {nombre} el {fecha}";
            var html = $"""
                <h3>Visita cancelada</h3>
                <p><strong>Inquilino:</strong> {nombre}</p>
                <p><strong>Fecha:</strong> {fecha}</p>
                <p><strong>Franja:</strong> {hora}</p>
                <p>El inquilino ha cancelado su visita a garita.</p>
                """;

            var mensajes = gestores.Select(email => new EmailMessage([email], asunto, html));
            await emailService.SendBulkAsync(mensajes, ct);
        }
        catch { /* notificación no bloquea */ }
    }

    private async Task<List<string>> GetGestoresEmailsAsync(Guid parkingId, CancellationToken ct)
    {
        var usuarios = await userManager.Users
            .Where(u => u.ParkingId == parkingId)
            .ToListAsync(ct);

        var emails = new List<string>();
        foreach (var u in usuarios)
            if (u.Email is not null && await userManager.IsInRoleAsync(u, "GESTOR"))
                emails.Add(u.Email);

        return emails;
    }

    // ── Helpers ─────────────────────────────────────────────────────────────

    private static string? ValidarFranjas(List<CrearFranjaRequest> franjas)
    {
        foreach (var f in franjas)
        {
            if (!TimeOnly.TryParse(f.HoraInicio, out var inicio) ||
                !TimeOnly.TryParse(f.HoraFin, out var fin))
                return "Formato de hora inválido. Use HH:mm.";
            if (fin <= inicio)
                return "La hora de fin debe ser posterior a la hora de inicio.";
        }
        return null;
    }

    public async Task<bool> HayDisponibilidadProximos7DiasAsync(Guid parkingId, CancellationToken ct)
    {
        var hoy = DateOnly.FromDateTime(DateTime.UtcNow);
        var limite = hoy.AddDays(7);
        return await db.DiasGarita
            .AnyAsync(d => d.ParkingId == parkingId && d.Fecha >= hoy && d.Fecha <= limite, ct);
    }
}
