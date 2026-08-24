using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using ParkingHub.Application.Contracts;
using ParkingHub.Domain.Community;
using ParkingHub.Infrastructure.Persistence;

namespace ParkingHub.Infrastructure.Community;

public class ComunidadFinanzasBackgroundService(
    IServiceScopeFactory scopeFactory,
    ILogger<ComunidadFinanzasBackgroundService> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await ProcesarAsync(stoppingToken);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                logger.LogError(ex, "Error en ComunidadFinanzasBackgroundService.");
            }

            await Task.Delay(TimeSpan.FromHours(24), stoppingToken);
        }
    }

    private async Task ProcesarAsync(CancellationToken ct)
    {
        using var scope = scopeFactory.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var emailService = scope.ServiceProvider.GetRequiredService<IEmailService>();
        var finanzasService = new ComunidadFinanzasService();

        await GenerarPagosPeriodicos(db, finanzasService, ct);
        await MarcarMorosos(db, emailService, ct);
    }

    internal async Task GenerarPagosPeriodicos(AppDbContext db, ComunidadFinanzasService finanzasService, CancellationToken ct)
    {
        var ahora = DateTime.UtcNow;
        var periodoActual = ahora.ToString("yyyy-MM");

        var conceptos = await db.ConceptosComunidad
            .Where(c => c.Tipo == TipoConcepto.CuotaPeriodica &&
                        c.Estado == EstadoConcepto.Activo &&
                        (c.FechaFin == null || c.FechaFin >= ahora))
            .ToListAsync(ct);

        foreach (var concepto in conceptos)
        {
            var propietarios = await db.Propietarios
                .Where(p => p.ParkingId == concepto.ParkingId)
                .ToListAsync(ct);

            var periodoAGenerar = concepto.FechaInicio > ahora
                ? concepto.FechaInicio.ToString("yyyy-MM")
                : periodoActual;

            var yaExiste = await db.PagosComunidad
                .AnyAsync(p => p.ConceptoId == concepto.Id && p.Periodo == periodoAGenerar, ct);

            if (yaExiste) continue;

            var fechaBase = DateTime.ParseExact(periodoAGenerar + "-01", "yyyy-MM-dd", null, System.Globalization.DateTimeStyles.AssumeUniversal).ToUniversalTime();
            var fechaVencimiento = finanzasService.CalcularFechaVencimiento(fechaBase, concepto.Periodicidad, concepto.Tipo);

            foreach (var propietario in propietarios)
            {
                db.PagosComunidad.Add(new PagoComunidad(Guid.NewGuid())
                {
                    ParkingId = concepto.ParkingId,
                    ConceptoId = concepto.Id,
                    PropietarioId = propietario.Id,
                    Periodo = periodoAGenerar,
                    Importe = concepto.Importe,
                    Estado = EstadoPagoComunidad.Pendiente,
                    FechaVencimiento = fechaVencimiento
                });
            }

            try
            {
                await db.SaveChangesAsync(ct);
                logger.LogInformation("Pagos comunidad generados para concepto {ConceptoId} periodo {Periodo}.", concepto.Id, periodoAGenerar);
            }
            catch (DbUpdateException ex) when (ex.InnerException?.Message.Contains("unique") == true ||
                                                ex.InnerException?.Message.Contains("duplicate") == true)
            {
                logger.LogWarning("Duplicado detectado al generar pagos para concepto {ConceptoId} — skip.", concepto.Id);
                db.ChangeTracker.Clear();
            }
        }
    }

    internal async Task MarcarMorosos(AppDbContext db, IEmailService emailService, CancellationToken ct)
    {
        var ahora = DateTime.UtcNow;

        var configuraciones = await db.ConfiguracionesComunidad.ToListAsync(ct);
        var configPorParking = configuraciones.ToDictionary(c => c.ParkingId);

        var pagosPendientes = await db.PagosComunidad
            .Include(p => p.Concepto)
            .Include(p => p.Propietario)
            .Where(p => p.Estado == EstadoPagoComunidad.Pendiente)
            .ToListAsync(ct);

        foreach (var pago in pagosPendientes)
        {
            if (!configPorParking.TryGetValue(pago.ParkingId, out var config))
                continue;

            var fechaLimiteMoroso = pago.FechaVencimiento.AddDays(config.DiasGraciaMoroso);
            if (ahora <= fechaLimiteMoroso)
                continue;

            pago.Estado = EstadoPagoComunidad.Moroso;

            try
            {
                await db.SaveChangesAsync(ct);

                var email = new EmailMessage(
                    To: [pago.Propietario.Email],
                    Subject: $"Pago de comunidad en mora — {pago.Concepto.Titulo}",
                    HtmlBody: $"""
                        <p>Estimado/a <strong>{pago.Propietario.NombreCompleto}</strong>,</p>
                        <p>Le informamos que su pago de comunidad por el concepto <strong>{pago.Concepto.Titulo}</strong>
                        por importe de <strong>{pago.Importe:C}</strong> con fecha de vencimiento
                        <strong>{pago.FechaVencimiento:dd/MM/yyyy}</strong> se encuentra en situación de mora.</p>
                        <p>Por favor, regularice su situación contactando con la administración del parking.</p>
                        <p>Saludos,<br/>ParkingHub</p>
                        """,
                    PlainTextBody: $"Su pago de comunidad '{pago.Concepto.Titulo}' de {pago.Importe:C} está en mora (venció el {pago.FechaVencimiento:dd/MM/yyyy})."
                );

                await emailService.SendAsync(email, ct);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error al marcar/notificar moroso pago {PagoId}.", pago.Id);
                db.ChangeTracker.Clear();
            }
        }
    }
}
