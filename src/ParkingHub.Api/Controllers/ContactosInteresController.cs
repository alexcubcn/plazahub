using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ParkingHub.Api.Models;
using ParkingHub.Application.Contracts;
using ParkingHub.Domain.Spots;
using ParkingHub.Infrastructure.Email;
using ParkingHub.Infrastructure.Persistence;

namespace ParkingHub.Api.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/anuncios-venta")]
public class ContactosInteresController(
    AppDbContext dbContext,
    IEmailService emailService,
    ILogger<ContactosInteresController> logger) : ControllerBase
{
    // POST /api/v1/anuncios-venta/{anuncioId}/contactos
    [AllowAnonymous]
    [HttpPost("{anuncioId:guid}/contactos")]
    [ProducesResponseType(typeof(ApiResponse<ContactoInteresCompraResponse>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Create(Guid anuncioId, [FromBody] CreateContactoRequest request, CancellationToken ct)
    {
        var anuncio = await dbContext.AnunciosVenta
            .Include(a => a.Plaza)
                .ThenInclude(p => p.Propietario)
            .FirstOrDefaultAsync(a => a.Id == anuncioId && a.Estado == EstadoAnuncio.Activo, ct);

        if (anuncio is null)
            return NotFound(ApiResponse.Fail("El anuncio no existe o no está activo."));

        var contacto = new ContactoInteresCompra(Guid.NewGuid())
        {
            AnuncioVentaId = anuncioId,
            Nombre = request.Nombre,
            Email = request.Email,
            Telefono = request.Telefono,
            Mensaje = request.Mensaje,
            Estado = EstadoContacto.Pendiente
        };

        dbContext.ContactosInteresCompra.Add(contacto);
        await dbContext.SaveChangesAsync(ct);

        // Notify owner if they have an email
        if (!string.IsNullOrWhiteSpace(anuncio.Plaza.Propietario.Email))
        {
            var email = ContactoInteresEmailBuilder.Build(
                anuncio.Plaza.Propietario.Email,
                anuncio.Plaza.NumeroPlaza,
                request.Nombre,
                request.Email,
                request.Telefono,
                request.Mensaje);
            try { await emailService.SendAsync(email, ct); }
            catch (Exception ex) { logger.LogWarning(ex, "Email de contacto de interés no enviado — continuando."); }
        }

        return StatusCode(StatusCodes.Status201Created,
            ApiResponse<ContactoInteresCompraResponse>.Ok(MapToResponse(contacto)));
    }

    // PATCH /api/v1/anuncios-venta/{anuncioId}/contactos/{contactoId}
    [Authorize(Roles = "ADMIN,SUPER_ADMIN")]
    [HttpPatch("{anuncioId:guid}/contactos/{contactoId:guid}")]
    [ProducesResponseType(typeof(ApiResponse<ContactoInteresCompraResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> UpdateEstado(Guid anuncioId, Guid contactoId, [FromBody] UpdateContactoEstadoRequest request, CancellationToken ct)
    {
        var estadosValidos = new[] { EstadoContacto.Contactado, EstadoContacto.Descartado };
        if (!estadosValidos.Contains(request.Estado))
            return UnprocessableEntity(ApiResponse.Fail($"Estado inválido. Valores permitidos: {string.Join(", ", estadosValidos)}."));

        var contacto = await dbContext.ContactosInteresCompra
            .FirstOrDefaultAsync(c => c.Id == contactoId && c.AnuncioVentaId == anuncioId, ct);

        if (contacto is null)
            return NotFound(ApiResponse.Fail("Contacto no encontrado."));

        contacto.Estado = request.Estado;
        await dbContext.SaveChangesAsync(ct);

        return Ok(ApiResponse<ContactoInteresCompraResponse>.Ok(MapToResponse(contacto)));
    }

    private static ContactoInteresCompraResponse MapToResponse(ContactoInteresCompra c) =>
        new(c.Id, c.AnuncioVentaId, c.Nombre, c.Email, c.Telefono, c.Mensaje, c.Estado, c.CreatedAt);
}
