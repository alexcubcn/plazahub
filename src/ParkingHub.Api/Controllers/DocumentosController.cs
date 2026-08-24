using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ParkingHub.Api.Models;
using ParkingHub.Application.Contracts;
using ParkingHub.Infrastructure.Community;
using ParkingHub.Infrastructure.Persistence;
using System.Security.Claims;

namespace ParkingHub.Api.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/documentos")]
[Authorize]
public class DocumentosController(
    ICurrentParkingContext parkingContext,
    DocumentosService documentosService,
    AppDbContext db,
    IConfiguration configuration) : ControllerBase
{
    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;
    private long MaxBytes => (configuration.GetValue<int>("FileStorage:MaxFileSizeMb", 20)) * 1024L * 1024L;

    // GET /documentos [autenticado]
    [HttpGet]
    public async Task<IActionResult> GetListado(CancellationToken ct)
    {
        var parkingId = parkingContext.ParkingId;
        if (parkingId is null) return NotFound(ApiResponse.Fail("Parking no encontrado."));

        var docs = await documentosService.GetListadoAsync(parkingId.Value, ct);

        var response = docs.Select(d => new DocumentoResumenResponse(
            d.Id, d.Nombre, d.Tipo, d.Descripcion, d.VersionVigenteId));

        return Ok(ApiResponse<IEnumerable<DocumentoResumenResponse>>.Ok(response));
    }

    // POST /documentos [ADMIN, SUPER_ADMIN] multipart/form-data
    [Authorize(Roles = "ADMIN,SUPER_ADMIN")]
    [HttpPost]
    [RequestSizeLimit(104857600)] // 100MB hard cap, soft cap from config
    public async Task<IActionResult> Crear(
        [FromForm] string nombre,
        [FromForm] string tipo,
        [FromForm] string? descripcion,
        IFormFile fichero,
        CancellationToken ct)
    {
        if (fichero.Length > MaxBytes)
            return UnprocessableEntity(ApiResponse.Fail($"El fichero supera el tamaño máximo permitido ({configuration["FileStorage:MaxFileSizeMb"]}MB)."));

        var parkingId = parkingContext.ParkingId;
        if (parkingId is null) return NotFound(ApiResponse.Fail("Parking no encontrado."));

        var parking = await db.Parkings.AsNoTracking().FirstOrDefaultAsync(p => p.Id == parkingId.Value, ct);
        if (parking is null) return NotFound(ApiResponse.Fail("Parking no encontrado."));

        await using var stream = fichero.OpenReadStream();
        var doc = await documentosService.CrearAsync(
            parkingId.Value, UserId, nombre, tipo, descripcion,
            stream, fichero.FileName, fichero.Length, parking.Slug, ct);

        return CreatedAtAction(nameof(GetVersiones), new { id = doc.Id },
            ApiResponse<DocumentoResumenResponse>.Ok(
                new DocumentoResumenResponse(doc.Id, doc.Nombre, doc.Tipo, doc.Descripcion, doc.VersionVigenteId)));
    }

    // GET /documentos/{id}/descargar [autenticado]
    [HttpGet("{id:guid}/descargar")]
    public async Task<IActionResult> Descargar(Guid id, CancellationToken ct)
    {
        var parkingId = parkingContext.ParkingId;
        if (parkingId is null) return NotFound(ApiResponse.Fail("Parking no encontrado."));

        var (stream, nombreOriginal) = await documentosService.GetStreamAsync(id, parkingId.Value, ct);
        if (stream is null) return NotFound(ApiResponse.Fail("Documento no encontrado o sin versión vigente."));

        return File(stream, "application/octet-stream", nombreOriginal);
    }

    // POST /documentos/{id}/versiones [ADMIN, SUPER_ADMIN]
    [Authorize(Roles = "ADMIN,SUPER_ADMIN")]
    [HttpPost("{id:guid}/versiones")]
    [RequestSizeLimit(104857600)]
    public async Task<IActionResult> SubirVersion(Guid id, IFormFile fichero, CancellationToken ct)
    {
        if (fichero.Length > MaxBytes)
            return UnprocessableEntity(ApiResponse.Fail($"El fichero supera el tamaño máximo permitido."));

        var parkingId = parkingContext.ParkingId;
        if (parkingId is null) return NotFound(ApiResponse.Fail("Parking no encontrado."));

        var parking = await db.Parkings.AsNoTracking().FirstOrDefaultAsync(p => p.Id == parkingId.Value, ct);
        if (parking is null) return NotFound(ApiResponse.Fail("Parking no encontrado."));

        await using var stream = fichero.OpenReadStream();
        var version = await documentosService.SubirVersionAsync(
            id, parkingId.Value, UserId, stream, fichero.FileName, fichero.Length, parking.Slug, ct);

        if (version is null) return NotFound(ApiResponse.Fail("Documento no encontrado."));

        return CreatedAtAction(nameof(GetVersiones), new { id },
            ApiResponse<VersionDocumentoResponse>.Ok(
                new VersionDocumentoResponse(version.Id, version.NumeroVersion,
                    version.NombreFicheroOriginal, version.TamanioBytes,
                    version.SubidoPorId, version.SubidoEn)));
    }

    // GET /documentos/{id}/versiones [autenticado]
    [HttpGet("{id:guid}/versiones")]
    public async Task<IActionResult> GetVersiones(Guid id, CancellationToken ct)
    {
        var parkingId = parkingContext.ParkingId;
        if (parkingId is null) return NotFound(ApiResponse.Fail("Parking no encontrado."));

        var versiones = await documentosService.GetVersionesAsync(id, parkingId.Value, ct);

        var response = versiones.Select(v => new VersionDocumentoResponse(
            v.Id, v.NumeroVersion, v.NombreFicheroOriginal, v.TamanioBytes, v.SubidoPorId, v.SubidoEn));

        return Ok(ApiResponse<IEnumerable<VersionDocumentoResponse>>.Ok(response));
    }

    // DELETE /documentos/{id} [ADMIN, SUPER_ADMIN]
    [Authorize(Roles = "ADMIN,SUPER_ADMIN")]
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Eliminar(Guid id, CancellationToken ct)
    {
        var parkingId = parkingContext.ParkingId;
        if (parkingId is null) return NotFound(ApiResponse.Fail("Parking no encontrado."));

        var eliminado = await documentosService.EliminarAsync(id, parkingId.Value, ct);
        if (!eliminado) return NotFound(ApiResponse.Fail("Documento no encontrado."));

        return NoContent();
    }
}
