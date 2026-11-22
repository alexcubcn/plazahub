using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ParkingHub.Application.Contracts;
using ParkingHub.Domain.Community;
using ParkingHub.Infrastructure.Auth;
using ParkingHub.Infrastructure.Persistence;

namespace ParkingHub.Infrastructure.Community;

public class IncidenciasService(
    AppDbContext db,
    UserManager<ApplicationUser> userManager,
    IEmailService emailService,
    IFileStorageService fileStorage)
{
    private const int MaxAdjuntos = 3;

    public async Task<Incidencia> CrearAsync(
        Guid parkingId,
        string autorId,
        CrearIncidenciaRequest request,
        CancellationToken ct)
    {
        var incidencia = new Incidencia(Guid.NewGuid())
        {
            ParkingId = parkingId,
            AutorId = autorId,
            Titulo = request.Titulo,
            Descripcion = request.Descripcion,
            Categoria = request.Categoria,
            Urgencia = request.Urgencia,
            Zona = request.Zona,
            Estado = EstadoIncidencia.Abierta,
            CreadaEn = DateTime.UtcNow
        };

        db.Incidencias.Add(incidencia);
        await db.SaveChangesAsync(ct);

        await NotificarGestoresAsync(incidencia, ct);

        return incidencia;
    }

    public async Task<Incidencia?> ActualizarEstadoAsync(
        Guid incidenciaId,
        Guid parkingId,
        ActualizarIncidenciaRequest request,
        string cerradoPorId,
        CancellationToken ct)
    {
        var incidencia = await db.Incidencias
            .FirstOrDefaultAsync(i => i.Id == incidenciaId && i.ParkingId == parkingId, ct);

        if (incidencia is null) return null;

        if (request.Estado is not null) incidencia.Estado = request.Estado;
        if (request.AsignadaAId is not null) incidencia.AsignadaAId = request.AsignadaAId;

        var esCierre = request.Estado is EstadoIncidencia.Resuelta or EstadoIncidencia.Cerrada;
        if (esCierre && incidencia.FechaResolucion is null)
        {
            incidencia.MotivoResolucion = request.MotivoResolucion;
            incidencia.FechaResolucion = DateTime.UtcNow;
            incidencia.CerradoPorId = cerradoPorId;
        }

        await db.SaveChangesAsync(ct);
        return incidencia;
    }

    public async Task<AdjuntoIncidencia?> AgregarAdjuntoAsync(
        Guid incidenciaId,
        Guid parkingId,
        string parkingSlug,
        IFormFile fichero,
        CancellationToken ct)
    {
        var incidencia = await db.Incidencias
            .Include(i => i.Adjuntos)
            .FirstOrDefaultAsync(i => i.Id == incidenciaId && i.ParkingId == parkingId, ct);

        if (incidencia is null) return null;

        if (incidencia.Adjuntos.Count >= MaxAdjuntos)
            throw new InvalidOperationException($"Se permiten como máximo {MaxAdjuntos} adjuntos por incidencia.");

        var ext = Path.GetExtension(fichero.FileName);
        var nombre = $"{Guid.NewGuid()}{ext}";
        await using var stream = fichero.OpenReadStream();
        var ruta = await fileStorage.SaveAsync(stream, parkingSlug, "incidencias", nombre, ct);

        var adjunto = new AdjuntoIncidencia(Guid.NewGuid())
        {
            IncidenciaId = incidenciaId,
            RutaFichero = ruta,
            NombreFicheroOriginal = fichero.FileName,
            TamanioBytes = fichero.Length,
            SubidoEn = DateTime.UtcNow
        };

        db.AdjuntosIncidencia.Add(adjunto);
        await db.SaveChangesAsync(ct);
        return adjunto;
    }

    public async Task<ComentarioIncidencia?> AgregarComentarioAsync(
        Guid incidenciaId,
        Guid parkingId,
        string autorId,
        string texto,
        CancellationToken ct)
    {
        var existe = await db.Incidencias
            .AnyAsync(i => i.Id == incidenciaId && i.ParkingId == parkingId, ct);

        if (!existe) return null;

        var comentario = new ComentarioIncidencia(Guid.NewGuid())
        {
            IncidenciaId = incidenciaId,
            AutorId = autorId,
            Texto = texto,
            CreadoEn = DateTime.UtcNow
        };

        db.ComentariosIncidencia.Add(comentario);
        await db.SaveChangesAsync(ct);
        return comentario;
    }

    public async Task<List<Incidencia>> GetListadoAsync(
        Guid parkingId,
        string userId,
        bool esGestor,
        string? estadoFiltro,
        string? categoriaFiltro,
        string? urgenciaFiltro,
        CancellationToken ct)
    {
        var query = db.Incidencias
            .AsNoTracking()
            .Include(i => i.Adjuntos)
            .Where(i => i.ParkingId == parkingId);

        if (!esGestor)
            query = query.Where(i => i.AutorId == userId);

        if (estadoFiltro is not null)
            query = query.Where(i => i.Estado == estadoFiltro);

        if (categoriaFiltro is not null)
            query = query.Where(i => i.Categoria == categoriaFiltro);

        if (urgenciaFiltro is not null)
            query = query.Where(i => i.Urgencia == urgenciaFiltro);

        return await query.OrderByDescending(i => i.CreadaEn).ToListAsync(ct);
    }

    public async Task<(Incidencia? Incidencia, List<ComentarioIncidencia> Comentarios)> GetDetalleAsync(
        Guid incidenciaId,
        Guid parkingId,
        string userId,
        bool esGestor,
        CancellationToken ct)
    {
        var incidencia = await db.Incidencias
            .AsNoTracking()
            .Include(i => i.Adjuntos)
            .FirstOrDefaultAsync(i => i.Id == incidenciaId && i.ParkingId == parkingId, ct);

        if (incidencia is null) return (null, []);

        if (!esGestor && incidencia.AutorId != userId) return (null, []);

        var comentarios = new List<ComentarioIncidencia>();
        if (esGestor)
        {
            comentarios = await db.ComentariosIncidencia
                .AsNoTracking()
                .Where(c => c.IncidenciaId == incidenciaId)
                .OrderBy(c => c.CreadoEn)
                .ToListAsync(ct);
        }

        return (incidencia, comentarios);
    }

    private async Task NotificarGestoresAsync(Incidencia incidencia, CancellationToken ct)
    {
        try
        {
            var gestores = await userManager.Users
                .Where(u => u.ParkingId == incidencia.ParkingId)
                .ToListAsync(ct);

            var destinatarios = new List<ApplicationUser>();
            foreach (var u in gestores)
                if (await userManager.IsInRoleAsync(u, "ADMIN") || await userManager.IsInRoleAsync(u, "GESTOR"))
                    destinatarios.Add(u);

            if (!destinatarios.Any()) return;

            var esSeguridad = incidencia.Categoria == CategoriaIncidencia.Seguridad
                              && incidencia.Urgencia is UrgenciaIncidencia.Alta or UrgenciaIncidencia.Urgente;
            var prefijo = esSeguridad ? "[SEGURIDAD] " : string.Empty;
            var asunto = $"[ParkingHub] {prefijo}Nueva incidencia [{incidencia.Urgencia}]: {incidencia.Titulo}";
            var zonaHtml = !string.IsNullOrWhiteSpace(incidencia.Zona)
                ? $"<p><strong>Zona:</strong> {incidencia.Zona}</p>"
                : string.Empty;
            var htmlBody = $"""
                <h2>Nueva incidencia reportada</h2>
                <p><strong>Título:</strong> {incidencia.Titulo}</p>
                <p><strong>Categoría:</strong> {incidencia.Categoria}</p>
                <p><strong>Urgencia:</strong> {incidencia.Urgencia}</p>
                {zonaHtml}
                <p><strong>Descripción:</strong> {incidencia.Descripcion}</p>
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
