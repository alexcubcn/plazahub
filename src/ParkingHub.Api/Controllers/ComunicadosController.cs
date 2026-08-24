using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ParkingHub.Api.Models;
using ParkingHub.Application.Contracts;
using ParkingHub.Domain.Community;
using ParkingHub.Infrastructure.Community;
using System.Security.Claims;

namespace ParkingHub.Api.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/comunicados")]
[Authorize]
public class ComunicadosController(
    ICurrentParkingContext parkingContext,
    ComunicadosService comunicadosService) : ControllerBase
{
    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;
    private string UserRole => User.FindFirstValue(ClaimTypes.Role) ?? string.Empty;

    // GET /comunicados [ADMIN, GESTOR, PROPIETARIO, INQUILINO]
    [HttpGet]
    public async Task<IActionResult> GetListado(CancellationToken ct)
    {
        var parkingId = parkingContext.ParkingId;
        if (parkingId is null) return NotFound(ApiResponse.Fail("Parking no encontrado."));

        var lista = await comunicadosService.GetListadoAsync(parkingId.Value, UserId, UserRole, ct);

        var response = lista.Select(x => new ComunicadoResumenResponse(
            x.Comunicado.Id, x.Comunicado.Titulo, x.Comunicado.Tipo,
            x.Comunicado.Destinatarios, x.Comunicado.PublicadoEn, x.Leido));

        return Ok(ApiResponse<IEnumerable<ComunicadoResumenResponse>>.Ok(response));
    }

    // POST /comunicados [ADMIN, GESTOR]
    [Authorize(Roles = "ADMIN,GESTOR,SUPER_ADMIN")]
    [HttpPost]
    public async Task<IActionResult> Crear([FromBody] CrearComunicadoRequest request, CancellationToken ct)
    {
        var parkingId = parkingContext.ParkingId;
        if (parkingId is null) return NotFound(ApiResponse.Fail("Parking no encontrado."));

        var comunicado = await comunicadosService.CrearAsync(
            parkingId.Value, UserId, request.Titulo, request.Cuerpo, request.Tipo, request.Destinatarios, ct);

        return CreatedAtAction(nameof(GetDetalle), new { id = comunicado.Id },
            ApiResponse<ComunicadoResumenResponse>.Ok(
                new ComunicadoResumenResponse(comunicado.Id, comunicado.Titulo, comunicado.Tipo,
                    comunicado.Destinatarios, comunicado.PublicadoEn, false)));
    }

    // GET /comunicados/{id} [ADMIN, GESTOR, PROPIETARIO]
    [Authorize(Roles = "ADMIN,GESTOR,PROPIETARIO,SUPER_ADMIN")]
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetDetalle(Guid id, CancellationToken ct)
    {
        var parkingId = parkingContext.ParkingId;
        if (parkingId is null) return NotFound(ApiResponse.Fail("Parking no encontrado."));

        var (comunicado, totalDestinatarios, totalLecturas) = await comunicadosService.GetDetalleAsync(id, parkingId.Value, ct);
        if (comunicado is null) return NotFound(ApiResponse.Fail("Comunicado no encontrado."));

        return Ok(ApiResponse<ComunicadoDetalleResponse>.Ok(
            new ComunicadoDetalleResponse(comunicado.Id, comunicado.Titulo, comunicado.Cuerpo,
                comunicado.Tipo, comunicado.Destinatarios, comunicado.AutorId,
                comunicado.PublicadoEn, totalDestinatarios, totalLecturas)));
    }

    // POST /comunicados/{id}/leer [PROPIETARIO, INQUILINO]
    [Authorize(Roles = "PROPIETARIO,INQUILINO")]
    [HttpPost("{id:guid}/leer")]
    public async Task<IActionResult> MarcarLeido(Guid id, CancellationToken ct)
    {
        var parkingId = parkingContext.ParkingId;
        if (parkingId is null) return NotFound(ApiResponse.Fail("Parking no encontrado."));

        var (comunicado, _, _) = await comunicadosService.GetDetalleAsync(id, parkingId.Value, ct);
        if (comunicado is null) return NotFound(ApiResponse.Fail("Comunicado no encontrado."));

        var role = UserRole;
        var destinatarios = comunicado.Destinatarios;
        if ((role == "INQUILINO" && destinatarios == DestinatariosComunicado.Propietarios) ||
            (role == "PROPIETARIO" && destinatarios == DestinatariosComunicado.Inquilinos))
            return Forbid();

        await comunicadosService.MarcarLeidoAsync(id, UserId, ct);
        return Ok(ApiResponse.Ok());
    }
}
