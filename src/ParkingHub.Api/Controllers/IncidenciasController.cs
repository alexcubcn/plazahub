using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using ParkingHub.Api.Models;
using ParkingHub.Application.Contracts;
using ParkingHub.Domain.Community;
using ParkingHub.Infrastructure.Auth;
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
    IncidenciasService incidenciasService,
    UserManager<ApplicationUser> userManager) : ControllerBase
{
    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;
    private string UserRole => User.FindFirstValue(ClaimTypes.Role) ?? string.Empty;
    private bool EsGestor => UserRole is "ADMIN" or "GESTOR" or "VIGILANTE" or "SUPER_ADMIN";

    // POST /incidencias [PROPIETARIO, INQUILINO, ADMIN, GESTOR]
    [HttpPost]
    public async Task<IActionResult> Crear([FromBody] CrearIncidenciaRequest request, CancellationToken ct)
    {
        var parkingId = parkingContext.ParkingId;
        if (parkingId is null) return NotFound(ApiResponse.Fail("Parking no encontrado."));

        var incidencia = await incidenciasService.CrearAsync(parkingId.Value, UserId, request, ct);
        var autorNombre = await GetDisplayNameAsync(UserId);

        return CreatedAtAction(nameof(GetDetalle), new { id = incidencia.Id },
            ApiResponse<IncidenciaListItemDto>.Ok(ToListItem(incidencia, autorNombre)));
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

        // Batch-resolve author + closer names to avoid N+1
        var userIds = lista.Select(i => i.AutorId)
            .Concat(lista.Where(i => i.CerradoPorId is not null).Select(i => i.CerradoPorId!))
            .Distinct().ToList();
        var nombres = new Dictionary<string, string>();
        foreach (var uid in userIds)
            nombres[uid] = await GetDisplayNameAsync(uid);

        return Ok(ApiResponse<IEnumerable<IncidenciaListItemDto>>.Ok(
            lista.Select(i => ToListItem(i,
                nombres.GetValueOrDefault(i.AutorId, ""),
                i.CerradoPorId is not null ? nombres.GetValueOrDefault(i.CerradoPorId, "") : null))));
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

        var cerradoPorNombre = incidencia.CerradoPorId is not null
            ? await GetDisplayNameAsync(incidencia.CerradoPorId)
            : null;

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
                c.Id, c.AutorId, c.Texto, c.CreadoEn)) : null,
            incidencia.MotivoResolucion,
            incidencia.FechaResolucion,
            cerradoPorNombre,
            incidencia.Zona);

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

        var esCierre = request.Estado is EstadoIncidencia.Resuelta or EstadoIncidencia.Cerrada;
        if (esCierre && string.IsNullOrWhiteSpace(request.MotivoResolucion))
            return UnprocessableEntity(ApiResponse.Fail("El motivo de resolución es obligatorio al cerrar una incidencia."));

        var incidencia = await incidenciasService.ActualizarEstadoAsync(id, parkingId.Value, request, UserId, ct);
        if (incidencia is null) return NotFound(ApiResponse.Fail("Incidencia no encontrada."));

        var autorNombre = await GetDisplayNameAsync(incidencia.AutorId);
        var cerradoPorNombre = incidencia.CerradoPorId is not null
            ? await GetDisplayNameAsync(incidencia.CerradoPorId)
            : null;
        return Ok(ApiResponse<IncidenciaListItemDto>.Ok(ToListItem(incidencia, autorNombre, cerradoPorNombre)));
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

    private static IncidenciaListItemDto ToListItem(Incidencia i, string autorNombre = "", string? cerradoPorNombre = null) =>
        new(i.Id, i.Titulo, i.Categoria, i.Urgencia, i.Estado, i.CreadaEn, i.Adjuntos.Count,
            autorNombre, i.MotivoResolucion, i.FechaResolucion, cerradoPorNombre, i.Zona);

    private async Task<string> GetDisplayNameAsync(string userId)
    {
        var user = await userManager.FindByIdAsync(userId);
        if (user is null) return string.Empty;
        return !string.IsNullOrWhiteSpace(user.FullName) ? user.FullName : user.Email ?? string.Empty;
    }
}
