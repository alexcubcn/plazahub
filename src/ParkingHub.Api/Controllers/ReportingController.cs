using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ParkingHub.Api.Models;
using ParkingHub.Application.Contracts;
using ParkingHub.Infrastructure.Reporting;

namespace ParkingHub.Api.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/reporting")]
[Authorize(Roles = "ADMIN,SUPER_ADMIN")]
public class ReportingController(
    ReportingService reportingService,
    ExcelExportService excelService,
    ICurrentParkingContext parkingContext) : ControllerBase
{
    private const string ExcelContentType =
        "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";

    // GET /reporting/financiero
    [HttpGet("financiero")]
    [ProducesResponseType(typeof(ApiResponse<ResumenFinancieroResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetFinanciero(CancellationToken ct)
    {
        var parkingId = parkingContext.ParkingId;
        if (parkingId is null) return NotFound(ApiResponse.Fail("Parking no encontrado."));

        var resumen = await reportingService.GetResumenFinancieroAsync(parkingId.Value, ct);
        return Ok(ApiResponse<ResumenFinancieroResponse>.Ok(resumen));
    }

    // GET /reporting/ocupacion
    [HttpGet("ocupacion")]
    [ProducesResponseType(typeof(ApiResponse<OcupacionPlazasResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetOcupacion(CancellationToken ct)
    {
        var parkingId = parkingContext.ParkingId;
        if (parkingId is null) return NotFound(ApiResponse.Fail("Parking no encontrado."));

        var ocupacion = await reportingService.GetOcupacionAsync(parkingId.Value, ct);
        return Ok(ApiResponse<OcupacionPlazasResponse>.Ok(ocupacion));
    }

    // GET /reporting/series?tipo=&meses=
    [HttpGet("series")]
    [ProducesResponseType(typeof(ApiResponse<SerieTemporalResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> GetSeries(
        [FromQuery] string tipo,
        [FromQuery] int meses = 6,
        CancellationToken ct = default)
    {
        var parkingId = parkingContext.ParkingId;
        if (parkingId is null) return NotFound(ApiResponse.Fail("Parking no encontrado."));

        try
        {
            var serie = await reportingService.GetSeriesAsync(parkingId.Value, tipo?.ToUpperInvariant() ?? "", meses, ct);
            return Ok(ApiResponse<SerieTemporalResponse>.Ok(serie));
        }
        catch (ArgumentException ex)
        {
            return UnprocessableEntity(ApiResponse.Fail(ex.Message));
        }
    }

    // GET /reporting/morosos/export
    [HttpGet("morosos/export")]
    public async Task<IActionResult> ExportMorosos(CancellationToken ct)
    {
        var parkingId = parkingContext.ParkingId;
        if (parkingId is null) return NotFound(ApiResponse.Fail("Parking no encontrado."));

        var slug = await GetSlugAsync(parkingId.Value, ct);
        var stream = await excelService.ExportMorosasAsync(parkingId.Value, ct);
        var filename = $"morosos-{slug}-{DateTime.UtcNow:yyyyMMdd}.xlsx";
        return File(stream, ExcelContentType, filename);
    }

    // GET /reporting/pagos-alquiler/export?mes=&estado=
    [HttpGet("pagos-alquiler/export")]
    public async Task<IActionResult> ExportPagosAlquiler(
        [FromQuery] string? mes,
        [FromQuery] string? estado,
        CancellationToken ct)
    {
        var parkingId = parkingContext.ParkingId;
        if (parkingId is null) return NotFound(ApiResponse.Fail("Parking no encontrado."));

        var slug = await GetSlugAsync(parkingId.Value, ct);
        var stream = await excelService.ExportPagosAlquilerAsync(parkingId.Value, mes, estado, ct);
        var filename = $"pagos-alquiler-{slug}-{DateTime.UtcNow:yyyyMMdd}.xlsx";
        return File(stream, ExcelContentType, filename);
    }

    // GET /reporting/cuotas/export?conceptoId=&estado=
    [HttpGet("cuotas/export")]
    public async Task<IActionResult> ExportCuotas(
        [FromQuery] Guid? conceptoId,
        [FromQuery] string? estado,
        CancellationToken ct)
    {
        var parkingId = parkingContext.ParkingId;
        if (parkingId is null) return NotFound(ApiResponse.Fail("Parking no encontrado."));

        var slug = await GetSlugAsync(parkingId.Value, ct);
        var stream = await excelService.ExportCuotasAsync(parkingId.Value, conceptoId, estado, ct);
        var filename = $"cuotas-{slug}-{DateTime.UtcNow:yyyyMMdd}.xlsx";
        return File(stream, ExcelContentType, filename);
    }

    // GET /reporting/turnos/export?desde=&hasta=
    [HttpGet("turnos/export")]
    public async Task<IActionResult> ExportTurnos(
        [FromQuery] DateTime? desde,
        [FromQuery] DateTime? hasta,
        CancellationToken ct)
    {
        var parkingId = parkingContext.ParkingId;
        if (parkingId is null) return NotFound(ApiResponse.Fail("Parking no encontrado."));

        var slug = await GetSlugAsync(parkingId.Value, ct);
        var stream = await excelService.ExportTurnosAsync(parkingId.Value, desde, hasta, ct);
        var filename = $"turnos-{slug}-{DateTime.UtcNow:yyyyMMdd}.xlsx";
        return File(stream, ExcelContentType, filename);
    }

    // GET /reporting/turnos/resumen
    [HttpGet("turnos/resumen")]
    [ProducesResponseType(typeof(ApiResponse<List<TurnoResumenResponse>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetUltimosTurnos(CancellationToken ct)
    {
        var parkingId = parkingContext.ParkingId;
        if (parkingId is null) return NotFound(ApiResponse.Fail("Parking no encontrado."));

        var turnos = await reportingService.GetUltimosTurnosAsync(parkingId.Value, ct);
        return Ok(ApiResponse<List<TurnoResumenResponse>>.Ok(turnos));
    }

    private async Task<string> GetSlugAsync(Guid parkingId, CancellationToken ct)
    {
        using var scope = HttpContext.RequestServices.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ParkingHub.Infrastructure.Persistence.AppDbContext>();
        var parking = await db.Parkings.FindAsync([parkingId], ct);
        return parking?.Slug ?? parkingId.ToString();
    }
}
