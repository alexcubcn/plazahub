using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ParkingHub.Api.Models;
using ParkingHub.Application.Contracts;
using ParkingHub.Infrastructure.Community;

namespace ParkingHub.Api.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/directorio")]
[Authorize]
public class DirectorioController(
    ICurrentParkingContext parkingContext,
    DirectorioService directorioService) : ControllerBase
{
    // GET /directorio [autenticado]
    [HttpGet]
    public async Task<IActionResult> GetListado([FromQuery] bool incluirInactivos = false, CancellationToken ct = default)
    {
        var parkingId = parkingContext.ParkingId;
        if (parkingId is null) return NotFound(ApiResponse.Fail("Parking no encontrado."));

        // Solo ADMIN puede ver inactivos
        if (incluirInactivos && !User.IsInRole("ADMIN") && !User.IsInRole("SUPER_ADMIN"))
            incluirInactivos = false;

        var contactos = await directorioService.GetListadoAsync(parkingId.Value, incluirInactivos, ct);

        var response = contactos.Select(c => new ContactoResponse(
            c.Id, c.Nombre, c.Telefono, c.Categoria, c.Descripcion, c.Email, c.Orden, c.Activo));

        return Ok(ApiResponse<IEnumerable<ContactoResponse>>.Ok(response));
    }

    // POST /directorio [ADMIN, SUPER_ADMIN]
    [Authorize(Roles = "ADMIN,SUPER_ADMIN")]
    [HttpPost]
    public async Task<IActionResult> Crear([FromBody] CrearContactoRequest request, CancellationToken ct)
    {
        var parkingId = parkingContext.ParkingId;
        if (parkingId is null) return NotFound(ApiResponse.Fail("Parking no encontrado."));

        var contacto = await directorioService.CrearAsync(
            parkingId.Value, request.Nombre, request.Telefono, request.Categoria,
            request.Descripcion, request.Email, request.Orden, ct);

        return Created($"/api/v1/directorio/{contacto.Id}",
            ApiResponse<ContactoResponse>.Ok(
                new ContactoResponse(contacto.Id, contacto.Nombre, contacto.Telefono,
                    contacto.Categoria, contacto.Descripcion, contacto.Email, contacto.Orden, contacto.Activo)));
    }

    // PUT /directorio/{id} [ADMIN, SUPER_ADMIN]
    [Authorize(Roles = "ADMIN,SUPER_ADMIN")]
    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Actualizar(Guid id, [FromBody] ActualizarContactoRequest request, CancellationToken ct)
    {
        var parkingId = parkingContext.ParkingId;
        if (parkingId is null) return NotFound(ApiResponse.Fail("Parking no encontrado."));

        var contacto = await directorioService.ActualizarAsync(
            id, parkingId.Value, request.Nombre, request.Telefono, request.Categoria,
            request.Descripcion, request.Email, request.Orden, ct);

        if (contacto is null) return NotFound(ApiResponse.Fail("Contacto no encontrado."));

        return Ok(ApiResponse<ContactoResponse>.Ok(
            new ContactoResponse(contacto.Id, contacto.Nombre, contacto.Telefono,
                contacto.Categoria, contacto.Descripcion, contacto.Email, contacto.Orden, contacto.Activo)));
    }

    // PATCH /directorio/{id} [ADMIN, SUPER_ADMIN]
    [Authorize(Roles = "ADMIN,SUPER_ADMIN")]
    [HttpPatch("{id:guid}")]
    public async Task<IActionResult> CambiarActivo(Guid id, [FromBody] CambiarActivoContactoRequest request, CancellationToken ct)
    {
        var parkingId = parkingContext.ParkingId;
        if (parkingId is null) return NotFound(ApiResponse.Fail("Parking no encontrado."));

        var contacto = await directorioService.CambiarActivoAsync(id, parkingId.Value, request.Activo, ct);
        if (contacto is null) return NotFound(ApiResponse.Fail("Contacto no encontrado."));

        return Ok(ApiResponse.Ok());
    }

    // DELETE /directorio/{id} [ADMIN, SUPER_ADMIN]
    [Authorize(Roles = "ADMIN,SUPER_ADMIN")]
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Eliminar(Guid id, CancellationToken ct)
    {
        var parkingId = parkingContext.ParkingId;
        if (parkingId is null) return NotFound(ApiResponse.Fail("Parking no encontrado."));

        var eliminado = await directorioService.EliminarAsync(id, parkingId.Value, ct);
        if (!eliminado) return NotFound(ApiResponse.Fail("Contacto no encontrado."));

        return NoContent();
    }
}
