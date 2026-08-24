using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ParkingHub.Api.Models;
using ParkingHub.Application.Contracts;
using ParkingHub.Infrastructure.Community;
using System.Security.Claims;

namespace ParkingHub.Api.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/reuniones")]
[Authorize]
public class ReunionesController(
    ICurrentParkingContext parkingContext,
    ReunionesService reunionesService) : ControllerBase
{
    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    // GET /reuniones [ADMIN, PROPIETARIO, SUPER_ADMIN]
    [Authorize(Roles = "ADMIN,PROPIETARIO,SUPER_ADMIN")]
    [HttpGet]
    public async Task<IActionResult> GetListado(CancellationToken ct)
    {
        var parkingId = parkingContext.ParkingId;
        if (parkingId is null) return NotFound(ApiResponse.Fail("Parking no encontrado."));

        var lista = await reunionesService.GetListadoAsync(parkingId.Value, UserId, ct);

        var response = lista.Select(x => new ReunionResumenResponse(
            x.Reunion.Id, x.Reunion.Titulo, x.Reunion.FechaHora, x.Reunion.Lugar,
            x.Reunion.Modalidad, x.Reunion.Estado, x.MiAsistencia));

        return Ok(ApiResponse<IEnumerable<ReunionResumenResponse>>.Ok(response));
    }

    // POST /reuniones [ADMIN, SUPER_ADMIN]
    [Authorize(Roles = "ADMIN,SUPER_ADMIN")]
    [HttpPost]
    public async Task<IActionResult> Crear([FromBody] CrearReunionRequest request, CancellationToken ct)
    {
        var parkingId = parkingContext.ParkingId;
        if (parkingId is null) return NotFound(ApiResponse.Fail("Parking no encontrado."));

        var reunion = await reunionesService.CrearAsync(
            parkingId.Value, UserId, request.Titulo, request.Descripcion,
            request.FechaHora, request.Lugar, request.Modalidad, ct);

        return CreatedAtAction(nameof(GetDetalle), new { id = reunion.Id },
            ApiResponse<ReunionResumenResponse>.Ok(
                new ReunionResumenResponse(reunion.Id, reunion.Titulo, reunion.FechaHora,
                    reunion.Lugar, reunion.Modalidad, reunion.Estado, "PENDIENTE")));
    }

    // GET /reuniones/{id} [ADMIN, PROPIETARIO, SUPER_ADMIN]
    [Authorize(Roles = "ADMIN,PROPIETARIO,SUPER_ADMIN")]
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetDetalle(Guid id, CancellationToken ct)
    {
        var parkingId = parkingContext.ParkingId;
        if (parkingId is null) return NotFound(ApiResponse.Fail("Parking no encontrado."));

        var (reunion, miAsistencia) = await reunionesService.GetDetalleAsync(id, parkingId.Value, UserId, ct);
        if (reunion is null) return NotFound(ApiResponse.Fail("Reunión no encontrada."));

        return Ok(ApiResponse<ReunionDetalleResponse>.Ok(
            new ReunionDetalleResponse(reunion.Id, reunion.Titulo, reunion.Descripcion,
                reunion.FechaHora, reunion.Lugar, reunion.Modalidad, reunion.Estado,
                reunion.Acta, miAsistencia)));
    }

    // PUT /reuniones/{id}/asistencia [PROPIETARIO]
    [Authorize(Roles = "PROPIETARIO")]
    [HttpPut("{id:guid}/asistencia")]
    public async Task<IActionResult> ConfirmarAsistencia(Guid id, [FromBody] ConfirmarAsistenciaRequest request, CancellationToken ct)
    {
        var parkingId = parkingContext.ParkingId;
        if (parkingId is null) return NotFound(ApiResponse.Fail("Parking no encontrado."));

        await reunionesService.ConfirmarAsistenciaAsync(id, UserId, request.Estado, ct);
        return Ok(ApiResponse.Ok());
    }

    // PUT /reuniones/{id}/acta [ADMIN, SUPER_ADMIN]
    [Authorize(Roles = "ADMIN,SUPER_ADMIN")]
    [HttpPut("{id:guid}/acta")]
    public async Task<IActionResult> PublicarActa(Guid id, [FromBody] PublicarActaRequest request, CancellationToken ct)
    {
        var parkingId = parkingContext.ParkingId;
        if (parkingId is null) return NotFound(ApiResponse.Fail("Parking no encontrado."));

        var reunion = await reunionesService.PublicarActaAsync(id, parkingId.Value, request.Acta, ct);
        if (reunion is null) return NotFound(ApiResponse.Fail("Reunión no encontrada."));

        return Ok(ApiResponse.Ok());
    }

    // PUT /reuniones/{id}/cancelar [ADMIN, SUPER_ADMIN]
    [Authorize(Roles = "ADMIN,SUPER_ADMIN")]
    [HttpPut("{id:guid}/cancelar")]
    public async Task<IActionResult> Cancelar(Guid id, CancellationToken ct)
    {
        var parkingId = parkingContext.ParkingId;
        if (parkingId is null) return NotFound(ApiResponse.Fail("Parking no encontrado."));

        var reunion = await reunionesService.CancelarAsync(id, parkingId.Value, ct);
        if (reunion is null) return NotFound(ApiResponse.Fail("Reunión no encontrada."));

        return Ok(ApiResponse.Ok());
    }
}
