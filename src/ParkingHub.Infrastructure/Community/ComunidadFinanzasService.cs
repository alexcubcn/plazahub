using ParkingHub.Domain.Community;
using ParkingHub.Domain.Spots;
using ParkingHub.Infrastructure.Persistence;

namespace ParkingHub.Infrastructure.Community;

public class ComunidadFinanzasService
{
    public List<PagoComunidad> GenerarPagosParaConcepto(
        ConceptoComunidad concepto,
        List<PropietarioProfile> propietarios,
        AppDbContext db)
    {
        var pagos = new List<PagoComunidad>();
        var fechaVencimiento = CalcularFechaVencimiento(concepto.FechaInicio, concepto.Periodicidad, concepto.Tipo);
        var periodo = concepto.Tipo == TipoConcepto.CuotaPeriodica
            ? concepto.FechaInicio.ToString("yyyy-MM")
            : null;

        foreach (var propietario in propietarios)
        {
            // Skip if already exists (idempotent)
            bool existe = periodo is not null
                ? db.PagosComunidad.Any(p => p.ConceptoId == concepto.Id && p.PropietarioId == propietario.Id && p.Periodo == periodo)
                : db.PagosComunidad.Any(p => p.ConceptoId == concepto.Id && p.PropietarioId == propietario.Id && p.Periodo == null);

            if (existe) continue;

            var pago = new PagoComunidad(Guid.NewGuid())
            {
                ParkingId = concepto.ParkingId,
                ConceptoId = concepto.Id,
                PropietarioId = propietario.Id,
                Periodo = periodo,
                Importe = concepto.Importe,
                Estado = EstadoPagoComunidad.Pendiente,
                FechaVencimiento = fechaVencimiento
            };

            pagos.Add(pago);
        }

        db.PagosComunidad.AddRange(pagos);
        return pagos;
    }

    public string CalcularSiguientePeriodo(string periodoActual, string periodicidad)
    {
        var fecha = DateTime.ParseExact(periodoActual, "yyyy-MM", null);
        var siguiente = periodicidad switch
        {
            PeriodicidadConcepto.Mensual => fecha.AddMonths(1),
            PeriodicidadConcepto.Trimestral => fecha.AddMonths(3),
            PeriodicidadConcepto.Anual => fecha.AddYears(1),
            _ => fecha.AddMonths(1)
        };
        return siguiente.ToString("yyyy-MM");
    }

    public DateTime CalcularFechaVencimiento(DateTime fechaInicio, string? periodicidad, string tipo)
    {
        if (tipo == TipoConcepto.Derrama)
            return fechaInicio.AddDays(30);

        return periodicidad switch
        {
            PeriodicidadConcepto.Mensual => new DateTime(fechaInicio.Year, fechaInicio.Month,
                DateTime.DaysInMonth(fechaInicio.Year, fechaInicio.Month), 23, 59, 59, DateTimeKind.Utc),
            PeriodicidadConcepto.Trimestral => fechaInicio.AddMonths(3).AddDays(-1),
            PeriodicidadConcepto.Anual => fechaInicio.AddYears(1).AddDays(-1),
            _ => fechaInicio.AddMonths(1)
        };
    }
}
