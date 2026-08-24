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
[Route("api/v{version:apiVersion}/sugerencias")]
[Authorize]
public class SugerenciasController(
    CurrentParkingContext parkingContext,
    SugerenciasService sugerenciasService) : ControllerBase
{
    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;
    private string UserRole => User.FindFirstValue(ClaimTypes.Role) ?? string.Empty;
    private bool EsGestor => UserRole is "ADMIN" or "GESTOR" or "SUPER_ADMIN";

    // POST /sugerencias [PROPIETARIO, INQUILINO, ADMIN, GESTOR]
    [HttpPost]
    public async Task<IActionResult> Crear([FromBody] CrearSugerenciaRequest request, CancellationToken ct)
    {
        var parkingId = parkingContext.ParkingId;
        if (parkingId is null) return NotFound(ApiResponse.Fail("Parking no encontrado."));

        var sugerencia = await sugerenciasService.CrearAsync(parkingId.Value, UserId, request, ct);

        return CreatedAtAction(nameof(GetDetalle), new { id = sugerencia.Id },
            ApiResponse<SugerenciaListItemDto>.Ok(ToListItem(sugerencia)));
    }

    // GET /sugerencias [todos autenticados]
    [HttpGet]
    public async Task<IActionResult> GetListado(
        [FromQuery] string? tipo,
        [FromQuery] string? estado,
        CancellationToken ct)
    {
        var parkingId = parkingContext.ParkingId;
        if (parkingId is null) return NotFound(ApiResponse.Fail("Parking no encontrado."));

        var lista = await sugerenciasService.GetListadoAsync(
            parkingId.Value, UserId, EsGestor, tipo, estado, ct);

        return Ok(ApiResponse<IEnumerable<SugerenciaListItemDto>>.Ok(lista.Select(ToListItem)));
    }

    // GET /sugerencias/{id} [todos autenticados]
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetDetalle(Guid id, CancellationToken ct)
    {
        var parkingId = parkingContext.ParkingId;
        if (parkingId is null) return NotFound(ApiResponse.Fail("Parking no encontrado."));

        var sugerencia = await sugerenciasService.GetDetalleAsync(id, parkingId.Value, UserId, EsGestor, ct);
        if (sugerencia is null) return NotFound(ApiResponse.Fail("Sugerencia/queja no encontrada."));

        return Ok(ApiResponse<SugerenciaDetalleDto>.Ok(new SugerenciaDetalleDto(
            sugerencia.Id,
            sugerencia.Tipo,
            sugerencia.Contenido,
            sugerencia.Estado,
            sugerencia.AutorId,
            sugerencia.Anonima,
            sugerencia.NotaRespuesta,
            sugerencia.CreadaEn)));
    }

    // PATCH /sugerencias/{id} [ADMIN, GESTOR]
    [Authorize(Roles = "ADMIN,GESTOR,SUPER_ADMIN")]
    [HttpPatch("{id:guid}")]
    public async Task<IActionResult> Actualizar(
        Guid id,
        [FromBody] ActualizarSugerenciaRequest request,
        CancellationToken ct)
    {
        var parkingId = parkingContext.ParkingId;
        if (parkingId is null) return NotFound(ApiResponse.Fail("Parking no encontrado."));

        var sugerencia = await sugerenciasService.ActualizarAsync(id, parkingId.Value, request, ct);
        if (sugerencia is null) return NotFound(ApiResponse.Fail("Sugerencia/queja no encontrada."));

        return Ok(ApiResponse<SugerenciaListItemDto>.Ok(ToListItem(sugerencia)));
    }

    private static SugerenciaListItemDto ToListItem(SugerenciaQueja s) =>
        new(s.Id, s.Tipo, s.Estado, s.AutorId, s.Anonima, s.CreadaEn);
}
