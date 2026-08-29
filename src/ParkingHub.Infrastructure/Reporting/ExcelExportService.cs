using ClosedXML.Excel;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ParkingHub.Domain.Community;
using ParkingHub.Domain.Spots;
using ParkingHub.Infrastructure.Auth;
using ParkingHub.Infrastructure.Persistence;

namespace ParkingHub.Infrastructure.Reporting;

public class ExcelExportService(AppDbContext db, UserManager<ApplicationUser> userManager)
{
    public async Task<Stream> ExportMorosasAsync(Guid parkingId, CancellationToken ct)
    {
        var parking = await db.Parkings.AsNoTracking().FirstOrDefaultAsync(p => p.Id == parkingId, ct);
        var morosos = await db.PagosComunidad
            .AsNoTracking()
            .Include(p => p.Concepto)
            .Include(p => p.Propietario)
            .Where(p => p.ParkingId == parkingId && p.Estado == EstadoPagoComunidad.Moroso)
            .OrderBy(p => p.Propietario.NombreCompleto)
            .ToListAsync(ct);

        var wb = new XLWorkbook();
        var ws = wb.Worksheets.Add("Morosos");

        ws.Cell(1, 1).Value = $"Morosos — {parking?.Slug ?? parkingId.ToString()}";
        ws.Cell(1, 1).Style.Font.Bold = true;
        ws.Cell(2, 1).Value = $"Generado: {DateTime.UtcNow:dd/MM/yyyy HH:mm} UTC";
        ws.Range(1, 1, 2, 8).Merge();

        var headers = new[] { "Propietario", "NIF", "Email", "Teléfono", "Concepto", "Importe", "Fecha Vencimiento", "Días de Mora" };
        for (int i = 0; i < headers.Length; i++)
        {
            ws.Cell(4, i + 1).Value = headers[i];
            ws.Cell(4, i + 1).Style.Font.Bold = true;
            ws.Cell(4, i + 1).Style.Fill.BackgroundColor = XLColor.LightGray;
        }

        var ahora = DateTime.UtcNow.Date;
        for (int i = 0; i < morosos.Count; i++)
        {
            var p = morosos[i];
            var row = 5 + i;
            ws.Cell(row, 1).Value = p.Propietario.NombreCompleto;
            ws.Cell(row, 2).Value = p.Propietario.Nif;
            ws.Cell(row, 3).Value = p.Propietario.Email;
            ws.Cell(row, 4).Value = p.Propietario.Telefono;
            ws.Cell(row, 5).Value = p.Concepto.Titulo;
            ws.Cell(row, 6).Value = p.Importe;
            ws.Cell(row, 6).Style.NumberFormat.Format = "#,##0.00 €";
            ws.Cell(row, 7).Value = p.FechaVencimiento.ToString("dd/MM/yyyy");
            ws.Cell(row, 8).Value = (ahora - p.FechaVencimiento.Date).Days;
        }

        ws.Columns().AdjustToContents();
        return ToStream(wb);
    }

    public async Task<Stream> ExportPagosAlquilerAsync(
        Guid parkingId, string? mes, string? estado, CancellationToken ct)
    {
        var query = db.PagosAlquiler
            .AsNoTracking()
            .Include(p => p.Contrato)
                .ThenInclude(c => c.Plaza)
                    .ThenInclude(pl => pl.Propietario)
            .Where(p => p.ParkingId == parkingId);

        if (!string.IsNullOrWhiteSpace(mes))
            query = query.Where(p => p.Periodo == mes);
        if (!string.IsNullOrWhiteSpace(estado))
            query = query.Where(p => p.Estado == estado.ToUpperInvariant());

        var pagos = await query.OrderByDescending(p => p.Periodo).ToListAsync(ct);

        var inquilinoIds = pagos.Select(p => p.InquilinoId).Distinct().ToList();
        var nombres = new Dictionary<string, string>();
        foreach (var id in inquilinoIds)
        {
            var u = await userManager.FindByIdAsync(id);
            if (u is not null) nombres[id] = u.FullName;
        }

        var wb = new XLWorkbook();
        var ws = wb.Worksheets.Add("Pagos Alquiler");

        var headers = new[] { "Plaza", "Propietario", "Inquilino", "Periodo", "Importe", "Método", "Estado", "Fecha Pago" };
        for (int i = 0; i < headers.Length; i++)
        {
            ws.Cell(1, i + 1).Value = headers[i];
            ws.Cell(1, i + 1).Style.Font.Bold = true;
            ws.Cell(1, i + 1).Style.Fill.BackgroundColor = XLColor.LightGray;
        }

        for (int i = 0; i < pagos.Count; i++)
        {
            var p = pagos[i];
            var row = 2 + i;
            ws.Cell(row, 1).Value = p.Contrato.Plaza.NumeroPlaza;
            ws.Cell(row, 2).Value = p.Contrato.Plaza.Propietario?.NombreCompleto ?? "—";
            ws.Cell(row, 3).Value = nombres.GetValueOrDefault(p.InquilinoId, "—");
            ws.Cell(row, 4).Value = p.Periodo;
            ws.Cell(row, 5).Value = p.Monto;
            ws.Cell(row, 5).Style.NumberFormat.Format = "#,##0.00 €";
            ws.Cell(row, 6).Value = p.Metodo;
            ws.Cell(row, 7).Value = p.Estado;
            ws.Cell(row, 8).Value = p.FechaPago.HasValue ? p.FechaPago.Value.ToString("dd/MM/yyyy") : "—";
        }

        ws.Columns().AdjustToContents();
        return ToStream(wb);
    }

    public async Task<Stream> ExportCuotasAsync(
        Guid parkingId, Guid? conceptoId, string? estado, CancellationToken ct)
    {
        var query = db.PagosComunidad
            .AsNoTracking()
            .Include(p => p.Concepto)
            .Include(p => p.Propietario)
            .Where(p => p.ParkingId == parkingId);

        if (conceptoId.HasValue)
            query = query.Where(p => p.ConceptoId == conceptoId.Value);
        if (!string.IsNullOrWhiteSpace(estado))
            query = query.Where(p => p.Estado == estado.ToUpperInvariant());

        var pagos = await query.OrderBy(p => p.Propietario.NombreCompleto).ToListAsync(ct);

        var wb = new XLWorkbook();
        var ws = wb.Worksheets.Add("Cuotas Comunidad");

        var headers = new[] { "Propietario", "NIF", "Concepto", "Periodo", "Importe", "Estado", "Fecha Pago" };
        for (int i = 0; i < headers.Length; i++)
        {
            ws.Cell(1, i + 1).Value = headers[i];
            ws.Cell(1, i + 1).Style.Font.Bold = true;
            ws.Cell(1, i + 1).Style.Fill.BackgroundColor = XLColor.LightGray;
        }

        for (int i = 0; i < pagos.Count; i++)
        {
            var p = pagos[i];
            var row = 2 + i;
            ws.Cell(row, 1).Value = p.Propietario.NombreCompleto;
            ws.Cell(row, 2).Value = p.Propietario.Nif;
            ws.Cell(row, 3).Value = p.Concepto.Titulo;
            ws.Cell(row, 4).Value = p.Periodo ?? "—";
            ws.Cell(row, 5).Value = p.Importe;
            ws.Cell(row, 5).Style.NumberFormat.Format = "#,##0.00 €";
            ws.Cell(row, 6).Value = p.Estado;
            ws.Cell(row, 7).Value = p.FechaPago.HasValue ? p.FechaPago.Value.ToString("dd/MM/yyyy") : "—";
        }

        ws.Columns().AdjustToContents();
        return ToStream(wb);
    }

    public async Task<Stream> ExportTurnosAsync(
        Guid parkingId, DateTime? desde, DateTime? hasta, CancellationToken ct)
    {
        var fechaDesde = desde?.ToUniversalTime() ?? DateTime.UtcNow.AddDays(-30);
        var fechaHasta = hasta?.ToUniversalTime() ?? DateTime.UtcNow;

        var turnos = await db.Turnos
            .AsNoTracking()
            .Where(t => t.ParkingId == parkingId &&
                        t.Estado == EstadoTurno.Cerrado &&
                        t.FechaInicio >= fechaDesde &&
                        t.FechaInicio <= fechaHasta)
            .OrderByDescending(t => t.FechaInicio)
            .ToListAsync(ct);

        var gestorIds = turnos.Select(t => t.GestorId).Distinct().ToList();
        var nombres = new Dictionary<string, string>();
        foreach (var id in gestorIds)
        {
            var u = await userManager.FindByIdAsync(id);
            if (u is not null) nombres[id] = u.FullName;
        }

        var wb = new XLWorkbook();
        var ws = wb.Worksheets.Add("Turnos");

        var headers = new[] { "Gestor", "Apertura", "Cierre", "Efectivo Cobrado", "Entregado a Propietarios", "En Caja al Cierre" };
        for (int i = 0; i < headers.Length; i++)
        {
            ws.Cell(1, i + 1).Value = headers[i];
            ws.Cell(1, i + 1).Style.Font.Bold = true;
            ws.Cell(1, i + 1).Style.Fill.BackgroundColor = XLColor.LightGray;
        }

        for (int i = 0; i < turnos.Count; i++)
        {
            var t = turnos[i];
            var row = 2 + i;
            ws.Cell(row, 1).Value = nombres.GetValueOrDefault(t.GestorId, t.GestorId);
            ws.Cell(row, 2).Value = t.FechaInicio.ToString("dd/MM/yyyy HH:mm");
            ws.Cell(row, 3).Value = t.FechaFin.HasValue ? t.FechaFin.Value.ToString("dd/MM/yyyy HH:mm") : "—";
            ws.Cell(row, 4).Value = t.EfectivoCobrado ?? 0m;
            ws.Cell(row, 4).Style.NumberFormat.Format = "#,##0.00 €";
            ws.Cell(row, 5).Value = t.EfectivoEntregadoPropietarios ?? 0m;
            ws.Cell(row, 5).Style.NumberFormat.Format = "#,##0.00 €";
            ws.Cell(row, 6).Value = t.EfectivoEnCajaCierre ?? 0m;
            ws.Cell(row, 6).Style.NumberFormat.Format = "#,##0.00 €";
        }

        ws.Columns().AdjustToContents();
        return ToStream(wb);
    }

    public async Task<Stream> ExportGastosAsync(
        Guid parkingId, DateTime? desde, DateTime? hasta, Guid? categoriaId, CancellationToken ct)
    {
        var query = db.GastosComunidad
            .AsNoTracking()
            .Include(g => g.Categoria)
            .Where(g => g.ParkingId == parkingId);

        if (desde.HasValue) query = query.Where(g => g.Fecha >= desde.Value);
        if (hasta.HasValue) query = query.Where(g => g.Fecha <= hasta.Value);
        if (categoriaId.HasValue) query = query.Where(g => g.CategoriaId == categoriaId.Value);

        var gastos = await query.OrderByDescending(g => g.Fecha).ToListAsync(ct);

        var creadorIds = gastos.Where(g => g.CreadoPorId != null).Select(g => g.CreadoPorId!).Distinct().ToList();
        var nombres = new Dictionary<string, string>();
        foreach (var id in creadorIds)
        {
            var u = await userManager.FindByIdAsync(id);
            if (u is not null) nombres[id] = !string.IsNullOrWhiteSpace(u.FullName) ? u.FullName : u.Email ?? id;
        }

        var wb = new XLWorkbook();
        var ws = wb.Worksheets.Add("Gastos Comunidad");

        var headers = new[] { "Fecha", "Categoría", "Descripción", "Proveedor", "Importe", "Recurrente", "Registrado por" };
        for (int i = 0; i < headers.Length; i++)
        {
            ws.Cell(1, i + 1).Value = headers[i];
            ws.Cell(1, i + 1).Style.Font.Bold = true;
            ws.Cell(1, i + 1).Style.Fill.BackgroundColor = XLColor.LightGray;
        }

        for (int i = 0; i < gastos.Count; i++)
        {
            var g = gastos[i];
            var row = 2 + i;
            ws.Cell(row, 1).Value = g.Fecha.ToString("dd/MM/yyyy");
            ws.Cell(row, 2).Value = g.Categoria?.Nombre ?? "—";
            ws.Cell(row, 3).Value = g.Descripcion;
            ws.Cell(row, 4).Value = g.Proveedor ?? "—";
            ws.Cell(row, 5).Value = g.Importe;
            ws.Cell(row, 5).Style.NumberFormat.Format = "#,##0.00 €";
            ws.Cell(row, 6).Value = g.EsRecurrente ? "Sí" : "No";
            ws.Cell(row, 7).Value = g.CreadoPorId != null ? nombres.GetValueOrDefault(g.CreadoPorId, "—") : "—";
        }

        if (gastos.Count > 0)
        {
            var totalRow = 2 + gastos.Count;
            ws.Cell(totalRow, 4).Value = "TOTAL";
            ws.Cell(totalRow, 4).Style.Font.Bold = true;
            ws.Cell(totalRow, 5).Value = gastos.Sum(g => g.Importe);
            ws.Cell(totalRow, 5).Style.Font.Bold = true;
            ws.Cell(totalRow, 5).Style.NumberFormat.Format = "#,##0.00 €";
        }

        ws.Columns().AdjustToContents();
        return ToStream(wb);
    }

    private static Stream ToStream(XLWorkbook wb)
    {
        var ms = new MemoryStream();
        wb.SaveAs(ms);
        ms.Position = 0;
        return ms;
    }
}
