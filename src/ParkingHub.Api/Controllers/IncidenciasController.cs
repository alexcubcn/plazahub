using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ParkingHub.Api.Models;
using ParkingHub.Application.Contracts;
using ParkingHub.Domain.Community;
using ParkingHub.Infrastructure.Community;
using ParkingHub.Infrastructure.Tenancy;
using System.Security.Claims;

namespace ParkingHub.Api.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/incidencias")]
[Authorize]
public class IncidenciasController(
    CurrentParkingContext parkingContext,
    IncidenciasService incidenciasService) : ControllerBase
{
    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;
    private string UserRole => User.FindFirstValue(ClaimTypes.Role) ?? string.Empty;
    private bool EsGestor => UserRole is "ADMIN" or "GESTOR" or "SUPER_ADMIN";

    // POST /incidencias [PROPIETARIO, INQUILINO, ADMIN, GESTOR]
    [HttpPost]
    public async Task<IActionResult> Crear([FromBody] CrearIncidenciaRequest request, CancellationToken ct)
    {
        var parkingId = parkingContext.ParkingId;
        if (parkingId is null) return NotFound(ApiResponse.Fail("Parking no encontrado."));

        var incidencia = await incidenciasService.CrearAsync(parkingId.Value, UserId, request, ct);

        return CreatedAtAction(nameof(GetDetalle), new { id = incidencia.Id },
            ApiResponse<IncidenciaListItemDto>.Ok(ToListItem(incidencia)));
    }

    // GET /incidencias [todos autenticados]
    [HttpGet]
    public async Task<IActionResult> GetListado(
        [FromQuery] string? estado,
        [FromQuery] string? categoria,
        [FromQuery] string? urgencia,
        CancellationToken ct)
    {
        var parkingId = parkingContext.ParkingId;
        if (parkingId is null) return NotFound(ApiResponse.Fail("Parking no encontrado."));

        var lista = await incidenciasService.GetListadoAsync(
            parkingId.Value, UserId, EsGestor, estado, categoria, urgencia, ct);

        return Ok(ApiResponse<IEnumerable<IncidenciaListItemDto>>.Ok(lista.Select(ToListItem)));
    }

    // GET /incidencias/{id} [todos autenticados]
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetDetalle(Guid id, CancellationToken ct)
    {
        var parkingId = parkingContext.ParkingId;
        if (parkingId is null) return NotFound(ApiResponse.Fail("Parking no encontrado."));

        var (incidencia, comentarios) = await incidenciasService.GetDetalleAsync(
            id, parkingId.Value, UserId, EsGestor, ct);

        if (incidencia is null) return NotFound(ApiResponse.Fail("Incidencia no encontrada."));

        var dto = new IncidenciaDetalleDto(
            incidencia.Id,
            incidencia.Titulo,
            incidencia.Descripcion,
            incidencia.Categoria,
            incidencia.Urgencia,
            incidencia.Estado,
            incidencia.AutorId,
            incidencia.AsignadaAId,
            incidencia.CreadaEn,
            incidencia.Adjuntos.Select(a => new AdjuntoIncidenciaDto(
                a.Id, a.NombreFicheroOriginal, a.TamanioBytes, a.SubidoEn)),
            EsGestor ? comentarios.Select(c => new ComentarioDto(
                c.Id, c.AutorId, c.Texto, c.CreadoEn)) : null);

        return Ok(ApiResponse<IncidenciaDetalleDto>.Ok(dto));
    }

    // PATCH /incidencias/{id} [ADMIN, GESTOR]
    [Authorize(Roles = "ADMIN,GESTOR,SUPER_ADMIN")]
    [HttpPatch("{id:guid}")]
    public async Task<IActionResult> ActualizarEstado(
        Guid id,
        [FromBody] ActualizarIncidenciaRequest request,
        CancellationToken ct)
    {
        var parkingId = parkingContext.ParkingId;
        if (parkingId is null) return NotFound(ApiResponse.Fail("Parking no encontrado."));

        var incidencia = await incidenciasService.ActualizarEstadoAsync(id, parkingId.Value, request, ct);
        if (incidencia is null) return NotFound(ApiResponse.Fail("Incidencia no encontrada."));

        return Ok(ApiResponse<IncidenciaListItemDto>.Ok(ToListItem(incidencia)));
    }

    // POST /incidencias/{id}/adjuntos [todos autenticados]
    [HttpPost("{id:guid}/adjuntos")]
    [RequestSizeLimit(104857600)]
    public async Task<IActionResult> AgregarAdjunto(
        Guid id,
        IFormFile fichero,
        CancellationToken ct)
    {
        var parkingId = parkingContext.ParkingId;
        if (parkingId is null) return NotFound(ApiResponse.Fail("Parking no encontrado."));

        var slug = parkingContext.Slug ?? parkingId.Value.ToString();

        try
        {
            var adjunto = await incidenciasService.AgregarAdjuntoAsync(id, parkingId.Value, slug, fichero, ct);
            if (adjunto is null) return NotFound(ApiResponse.Fail("Incidencia no encontrada."));

            return CreatedAtAction(nameof(GetDetalle), new { id },
                ApiResponse<AdjuntoIncidenciaDto>.Ok(new AdjuntoIncidenciaDto(
                    adjunto.Id, adjunto.NombreFicheroOriginal, adjunto.TamanioBytes, adjunto.SubidoEn)));
        }
        catch (InvalidOperationException ex)
        {
            return UnprocessableEntity(ApiResponse.Fail(ex.Message));
        }
    }

    // POST /incidencias/{id}/comentarios [ADMIN, GESTOR]
    [Authorize(Roles = "ADMIN,GESTOR,SUPER_ADMIN")]
    [HttpPost("{id:guid}/comentarios")]
    public async Task<IActionResult> AgregarComentario(
        Guid id,
        [FromBody] CrearComentarioRequest request,
        CancellationToken ct)
    {
        var parkingId = parkingContext.ParkingId;
        if (parkingId is null) return NotFound(ApiResponse.Fail("Parking no encontrado."));

        var comentario = await incidenciasService.AgregarComentarioAsync(id, parkingId.Value, UserId, request.Texto, ct);
        if (comentario is null) return NotFound(ApiResponse.Fail("Incidencia no encontrada."));

        return CreatedAtAction(nameof(GetDetalle), new { id },
            ApiResponse<ComentarioDto>.Ok(new ComentarioDto(
                comentario.Id, comentario.AutorId, comentario.Texto, comentario.CreadoEn)));
    }

    private static IncidenciaListItemDto ToListItem(Incidencia i) =>
        new(i.Id, i.Titulo, i.Categoria, i.Urgencia, i.Estado, i.CreadaEn, i.Adjuntos.Count);
}
