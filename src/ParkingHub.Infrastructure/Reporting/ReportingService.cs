using Microsoft.EntityFrameworkCore;
using ParkingHub.Application.Contracts;
using ParkingHub.Domain.Community;
using ParkingHub.Domain.Spots;
using ParkingHub.Infrastructure.Persistence;

namespace ParkingHub.Infrastructure.Reporting;

public class ReportingService(AppDbContext db)
{
    public async Task<ResumenFinancieroResponse> GetResumenFinancieroAsync(Guid parkingId, CancellationToken ct)
    {
        var ahora = DateTime.UtcNow;
        var periodoActual = ahora.ToString("yyyy-MM");

        var ingresosAlquiler = await db.PagosAlquiler
            .Where(p => p.ParkingId == parkingId &&
                        p.Periodo == periodoActual &&
                        (p.Estado == EstadoPago.EntregadoPropietario || p.Estado == EstadoPago.Confirmado))
            .SumAsync(p => p.Monto, ct);

        var cuotasRecaudadas = await db.PagosComunidad
            .Where(p => p.ParkingId == parkingId &&
                        p.Periodo == periodoActual &&
                        p.Estado == EstadoPagoComunidad.Pagada)
            .SumAsync(p => p.Importe, ct);

        var morosos = await db.PagosComunidad
            .Where(p => p.ParkingId == parkingId && p.Estado == EstadoPagoComunidad.Moroso)
            .GroupBy(_ => 1)
            .Select(g => new { Count = g.Count(), Total = g.Sum(p => p.Importe) })
            .FirstOrDefaultAsync(ct);

        var contratosActivos = await db.ContratosAlquiler
            .CountAsync(p => p.ParkingId == parkingId && p.Estado == EstadoContrato.Activo, ct);

        var config = await db.ConfiguracionesComunidad
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.ParkingId == parkingId, ct);

        return new ResumenFinancieroResponse(
            IngresosAlquilerMesActual: ingresosAlquiler,
            CuotasRecaudadasMesActual: cuotasRecaudadas,
            TotalMorosos: morosos?.Count ?? 0,
            ImporteMorosos: morosos?.Total ?? 0m,
            ContratosActivos: contratosActivos,
            IbanComunidad: config?.IbanComunidad);
    }

    public async Task<OcupacionPlazasResponse> GetOcupacionAsync(Guid parkingId, CancellationToken ct)
    {
        var conteos = await db.PlazasParking
            .Where(p => p.ParkingId == parkingId)
            .GroupBy(p => p.Estado)
            .Select(g => new { Estado = g.Key, Count = g.Count() })
            .ToListAsync(ct);

        int Get(string estado) => conteos.FirstOrDefault(c => c.Estado == estado)?.Count ?? 0;

        var disponibles = Get(EstadoPlaza.Disponible);
        var alquiladas = Get(EstadoPlaza.Alquilada);
        var enVenta = Get(EstadoPlaza.EnVenta);
        var usoPropio = Get(EstadoPlaza.UsoPropio);
        var mantenimiento = Get(EstadoPlaza.Mantenimiento);
        var total = conteos.Sum(c => c.Count);
        var porcentaje = total > 0 ? Math.Round((decimal)alquiladas / total * 100, 2) : 0m;

        return new OcupacionPlazasResponse(total, disponibles, alquiladas, enVenta, usoPropio, mantenimiento, porcentaje);
    }

    public async Task<SerieTemporalResponse> GetSeriesAsync(
        Guid parkingId, string tipo, int meses, CancellationToken ct)
    {
        if (!TipoSerie.Validos.Contains(tipo))
            throw new ArgumentException($"Tipo inválido. Valores válidos: {string.Join(", ", TipoSerie.Validos)}", nameof(tipo));

        meses = Math.Clamp(meses, 1, 12);

        var ahora = DateTime.UtcNow;
        var periodos = Enumerable.Range(0, meses)
            .Select(i => ahora.AddMonths(-i))
            .OrderBy(d => d)
            .Select(d => d.ToString("yyyy-MM"))
            .ToList();

        List<SerieTemporalPoint> puntos;

        switch (tipo)
        {
            case TipoSerie.IngresosAlquiler:
            {
                var datos = await db.PagosAlquiler
                    .Where(p => p.ParkingId == parkingId &&
                                periodos.Contains(p.Periodo!) &&
                                (p.Estado == EstadoPago.EntregadoPropietario || p.Estado == EstadoPago.Confirmado))
                    .GroupBy(p => p.Periodo!)
                    .Select(g => new { Periodo = g.Key, Importe = g.Sum(p => p.Monto) })
                    .ToListAsync(ct);

                puntos = periodos.Select(p =>
                {
                    var d = datos.FirstOrDefault(x => x.Periodo == p);
                    return new SerieTemporalPoint(p, d?.Importe ?? 0m, 0);
                }).ToList();
                break;
            }
            case TipoSerie.CuotasRecaudadas:
            {
                var datos = await db.PagosComunidad
                    .Where(p => p.ParkingId == parkingId &&
                                p.Estado == EstadoPagoComunidad.Pagada &&
                                p.Periodo != null && periodos.Contains(p.Periodo))
                    .GroupBy(p => p.Periodo!)
                    .Select(g => new { Periodo = g.Key, Importe = g.Sum(p => p.Importe) })
                    .ToListAsync(ct);

                puntos = periodos.Select(p =>
                {
                    var d = datos.FirstOrDefault(x => x.Periodo == p);
                    return new SerieTemporalPoint(p, d?.Importe ?? 0m, 0);
                }).ToList();
                break;
            }
            default: // MorososAcumulados
            {
                var fechaDesde = ahora.AddMonths(-meses + 1);
                var datos = await db.PagosComunidad
                    .Where(p => p.ParkingId == parkingId &&
                                p.Estado == EstadoPagoComunidad.Moroso &&
                                p.FechaVencimiento >= fechaDesde)
                    .Select(p => new { p.FechaVencimiento.Year, p.FechaVencimiento.Month })
                    .ToListAsync(ct);

                var agrupado = datos
                    .GroupBy(p => $"{p.Year:D4}-{p.Month:D2}")
                    .ToDictionary(g => g.Key, g => g.Count());

                puntos = periodos.Select(p =>
                    new SerieTemporalPoint(p, 0m, agrupado.GetValueOrDefault(p, 0))).ToList();
                break;
            }
        }

        return new SerieTemporalResponse(tipo, puntos);
    }
}
