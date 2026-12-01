using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ParkingHub.Api.Models;
using ParkingHub.Application.Contracts;
using ParkingHub.Domain.Auth;
using ParkingHub.Domain.Spots;
using ParkingHub.Infrastructure.Auth;
using ParkingHub.Infrastructure.Email;
using ParkingHub.Infrastructure.Persistence;
using System.Security.Claims;

namespace ParkingHub.Api.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/spots")]
[Authorize]
public class SpotsController(
    AppDbContext dbContext,
    ICurrentParkingContext parkingContext,
    UserManager<ApplicationUser> userManager,
    IEmailService emailService,
    IConfiguration configuration,
    IFileStorageService fileStorage,
    ILogger<SpotsController> logger) : ControllerBase
{
    // GET /api/v1/spots/catalogo  — catálogo público (AllowAnonymous)
    [AllowAnonymous]
    [HttpGet("catalogo")]
    [ProducesResponseType(typeof(ApiResponse<List<SpotCatalogoResponse>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetCatalogo(
        [FromQuery] string? estado,
        [FromQuery] int? planta,
        [FromQuery] string? tipoVehiculo,
        CancellationToken ct)
    {
        var parkingId = parkingContext.ParkingId;
        if (parkingId is null)
            return NotFound(ApiResponse.Fail("Parking no encontrado."));

        var query = dbContext.PlazasParking
            .AsNoTracking()
            .Include(s => s.Caracteristicas)
            .Include(s => s.Fotos.OrderBy(f => f.Orden))
            .Include(s => s.AnunciosVenta.Where(a => a.Estado == EstadoAnuncio.Activo))
            .Where(s => s.ParkingId == parkingId.Value);

        if (!string.IsNullOrWhiteSpace(estado))
            query = query.Where(s => s.Estado == estado.ToUpperInvariant());
        if (planta.HasValue)
            query = query.Where(s => s.Caracteristicas != null && s.Caracteristicas.Planta == planta.Value);
        if (!string.IsNullOrWhiteSpace(tipoVehiculo))
            query = query.Where(s => s.Caracteristicas != null &&
                s.Caracteristicas.TiposVehiculoAceptados != null &&
                s.Caracteristicas.TiposVehiculoAceptados.Contains(tipoVehiculo.ToUpperInvariant()));

        var spots = await query.OrderBy(s => s.NumeroPlaza).ToListAsync(ct);
        var result = spots.Select(MapToCatalogo).ToList();
        return Ok(ApiResponse<List<SpotCatalogoResponse>>.Ok(result));
    }

    // POST /api/v1/spots
    [Authorize(Roles = "ADMIN,SUPER_ADMIN")]
    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<SpotSummaryResponse>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Create([FromBody] CreateSpotRequest request, CancellationToken ct)
    {
        var parkingId = parkingContext.ParkingId!.Value;

        var propietario = await dbContext.Propietarios
            .FirstOrDefaultAsync(p => p.Id == request.PropietarioId && p.ParkingId == parkingId, ct);
        if (propietario is null)
            return UnprocessableEntity(ApiResponse.Fail("El propietario no existe en este parking."));

        if (await dbContext.PlazasParking.AnyAsync(
                s => s.ParkingId == parkingId && s.NumeroPlaza == request.NumeroPlaza, ct))
            return UnprocessableEntity(ApiResponse.Fail("Ya existe una plaza con ese número en este parking."));

        var spot = new PlazaParking(Guid.NewGuid())
        {
            ParkingId = parkingId,
            PropietarioId = request.PropietarioId,
            NumeroPlaza = request.NumeroPlaza,
            Estado = EstadoPlaza.Disponible,
            FlexHabilitada = request.FlexHabilitada,
            DelegadaAGestor = request.DelegadaAGestor
        };

        dbContext.PlazasParking.Add(spot);
        await dbContext.SaveChangesAsync(ct);

        return CreatedAtAction(nameof(GetById), new { id = spot.Id, version = "1" },
            ApiResponse<SpotSummaryResponse>.Ok(MapToSummary(spot, propietario.NombreCompleto)));
    }

    // GET /api/v1/spots
    [Authorize(Roles = "ADMIN,GESTOR,SUPER_ADMIN")]
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<List<SpotSummaryResponse>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(
        [FromQuery] string? estado,
        [FromQuery] Guid? propietarioId,
        [FromQuery] bool? flexHabilitada,
        CancellationToken ct)
    {
        var parkingId = parkingContext.ParkingId!.Value;

        var query = dbContext.PlazasParking
            .AsNoTracking()
            .Include(s => s.Propietario)
            .Where(s => s.ParkingId == parkingId);

        if (!string.IsNullOrWhiteSpace(estado))
            query = query.Where(s => s.Estado == estado.ToUpperInvariant());
        if (propietarioId.HasValue)
            query = query.Where(s => s.PropietarioId == propietarioId.Value);
        if (flexHabilitada.HasValue)
            query = query.Where(s => s.FlexHabilitada == flexHabilitada.Value);

        var spots = await query.OrderBy(s => s.NumeroPlaza).ToListAsync(ct);

        var spotIds = spots.ConvertAll(s => s.Id);
        var inquilinosPorPlaza = await dbContext.ContratosAlquiler
            .AsNoTracking()
            .Where(c => spotIds.Contains(c.PlazaId) && c.Estado == EstadoContrato.Activo)
            .Join(dbContext.Users,
                  c => c.InquilinoId,
                  u => u.Id,
                  (c, u) => new { c.PlazaId, InquilinoId = c.InquilinoId, NombreInquilino = u.FullName != "" ? u.FullName : u.Email })
            .ToDictionaryAsync(x => x.PlazaId, ct);

        var result = spots.Select(s =>
        {
            inquilinosPorPlaza.TryGetValue(s.Id, out var inq);
            return MapToSummary(s, s.Propietario?.NombreCompleto ?? "Sin propietario", inq?.InquilinoId, inq?.NombreInquilino);
        }).ToList();

        return Ok(ApiResponse<List<SpotSummaryResponse>>.Ok(result));
    }

    // GET /api/v1/spots/mias
    [Authorize(Roles = "PROPIETARIO")]
    [HttpGet("mias")]
    [ProducesResponseType(typeof(ApiResponse<List<SpotSummaryResponse>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetMias(CancellationToken ct)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var propietario = await dbContext.Propietarios
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.UserId == userId, ct);

        if (propietario is null)
            return Ok(ApiResponse<List<SpotSummaryResponse>>.Ok([]));

        var rawSpots = await dbContext.PlazasParking
            .AsNoTracking()
            .Include(s => s.Caracteristicas)
            .Where(s => s.PropietarioId == propietario.Id)
            .OrderBy(s => s.NumeroPlaza)
            .ToListAsync(ct);

        var spots = rawSpots.Select(s => MapToSummary(s, propietario.NombreCompleto)).ToList();
        return Ok(ApiResponse<List<SpotSummaryResponse>>.Ok(spots));
    }

    // GET /api/v1/spots/{id}  — detalle público (AllowAnonymous)
    [AllowAnonymous]
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse<SpotCatalogoResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        var parkingId = parkingContext.ParkingId;

        var spot = await dbContext.PlazasParking
            .AsNoTracking()
            .Include(s => s.Caracteristicas)
            .Include(s => s.Fotos.OrderBy(f => f.Orden))
            .Include(s => s.AnunciosVenta.Where(a => a.Estado == EstadoAnuncio.Activo))
            .FirstOrDefaultAsync(s => s.Id == id && (parkingId == null || s.ParkingId == parkingId.Value), ct);

        if (spot is null)
            return NotFound(ApiResponse.Fail("Plaza no encontrada."));

        return Ok(ApiResponse<SpotCatalogoResponse>.Ok(MapToCatalogo(spot)));
    }

    // GET /api/v1/spots/{id}/admin — detalle completo (requiere autenticación)
    [HttpGet("{id:guid}/admin")]
    [Authorize(Roles = "ADMIN,GESTOR,SUPER_ADMIN,PROPIETARIO")]
    [ProducesResponseType(typeof(ApiResponse<SpotResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetByIdAdmin(Guid id, CancellationToken ct)
    {
        var spot = await dbContext.PlazasParking
            .AsNoTracking()
            .Include(s => s.Propietario)
            .Include(s => s.Caracteristicas)
            .Include(s => s.Fotos.OrderBy(f => f.Orden))
            .FirstOrDefaultAsync(s => s.Id == id, ct);

        if (spot is null)
            return NotFound(ApiResponse.Fail("Plaza no encontrada."));

        if (!CanReadSpot(spot))
            return StatusCode(403, ApiResponse.Fail("No tienes acceso a esta plaza."));

        return Ok(ApiResponse<SpotResponse>.Ok(MapToResponse(spot)));
    }

    // PATCH /api/v1/spots/{id}/owner — asignar/reasignar propietario (ADMIN)
    [HttpPatch("{id:guid}/owner")]
    [Authorize(Roles = "ADMIN,SUPER_ADMIN")]
    [ProducesResponseType(typeof(ApiResponse<SpotSummaryResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> AssignOwner(Guid id, [FromBody] AssignOwnerRequest request, CancellationToken ct)
    {
        var parkingId = parkingContext.ParkingId!.Value;

        var spot = await dbContext.PlazasParking
            .Include(s => s.Propietario)
            .FirstOrDefaultAsync(s => s.Id == id && s.ParkingId == parkingId, ct);

        if (spot is null)
            return NotFound(ApiResponse.Fail("Plaza no encontrada."));

        var propietario = await dbContext.Propietarios
            .FirstOrDefaultAsync(p => p.Id == request.PropietarioId && p.ParkingId == parkingId, ct);

        if (propietario is null)
            return UnprocessableEntity(ApiResponse.Fail("El propietario no existe en este parking."));

        spot.PropietarioId = request.PropietarioId;
        await dbContext.SaveChangesAsync(ct);

        return Ok(ApiResponse<SpotSummaryResponse>.Ok(MapToSummary(spot, propietario.NombreCompleto)));
    }

    // DELETE /api/v1/spots/{id}
    [Authorize(Roles = "ADMIN,SUPER_ADMIN")]
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        var spot = await dbContext.PlazasParking
            .FirstOrDefaultAsync(s => s.Id == id, ct);

        if (spot is null)
            return NotFound(ApiResponse.Fail("Plaza no encontrada."));

        if (spot.Estado != EstadoPlaza.Disponible && spot.Estado != EstadoPlaza.Mantenimiento)
            return UnprocessableEntity(ApiResponse.Fail(
                "Solo se puede eliminar una plaza en estado DISPONIBLE o MANTENIMIENTO."));

        dbContext.PlazasParking.Remove(spot);
        await dbContext.SaveChangesAsync(ct);
        return NoContent();
    }

    // PATCH /api/v1/spots/{id}/estado
    [HttpPatch("{id:guid}/estado")]
    [ProducesResponseType(typeof(ApiResponse<SpotSummaryResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status422UnprocessableEntity)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> CambiarEstado(Guid id, [FromBody] UpdateSpotEstadoRequest request, CancellationToken ct)
    {
        var spot = await dbContext.PlazasParking
            .Include(s => s.Propietario)
            .Include(s => s.AnunciosVenta.Where(a => a.Estado == EstadoAnuncio.Activo))
            .FirstOrDefaultAsync(s => s.Id == id, ct);

        if (spot is null)
            return NotFound(ApiResponse.Fail("Plaza no encontrada."));

        if (!CanChangeEstado(spot))
            return StatusCode(403, ApiResponse.Fail("No tienes permiso para cambiar el estado de esta plaza."));

        var nuevoEstado = request.Estado.ToUpperInvariant();

        if (nuevoEstado == EstadoPlaza.Alquilada)
            return UnprocessableEntity(ApiResponse.Fail(
                "Este estado solo lo gestiona el sistema al crear un contrato de alquiler."));

        if (spot.Estado == EstadoPlaza.Alquilada)
            return UnprocessableEntity(ApiResponse.Fail(
                "Una plaza alquilada solo puede cambiar de estado finalizando o cancelando el contrato activo."));

        if (!EstadoPlaza.EsTransicionValida(spot.Estado, nuevoEstado))
            return UnprocessableEntity(ApiResponse.Fail(
                $"La transición de {spot.Estado} a {nuevoEstado} no está permitida."));

        // Al poner EN_VENTA: crear AnuncioVenta
        if (nuevoEstado == EstadoPlaza.EnVenta)
        {
            if (string.IsNullOrWhiteSpace(request.VisibilidadPrecio))
                return UnprocessableEntity(ApiResponse.Fail("El campo VisibilidadPrecio es requerido al poner la plaza EN_VENTA."));

            var anuncio = new AnuncioVenta(Guid.NewGuid())
            {
                PlazaId = spot.Id,
                PrecioVenta = request.PrecioVenta,
                VisibilidadPrecio = request.VisibilidadPrecio.ToUpperInvariant(),
                DescripcionVenta = request.DescripcionVenta,
                Estado = EstadoAnuncio.Activo
            };
            dbContext.AnunciosVenta.Add(anuncio);
        }

        // Al salir de EN_VENTA: cancelar anuncio activo
        if (spot.Estado == EstadoPlaza.EnVenta && nuevoEstado != EstadoPlaza.EnVenta)
        {
            var anuncioActivo = spot.AnunciosVenta.FirstOrDefault();
            if (anuncioActivo is not null)
                anuncioActivo.Estado = EstadoAnuncio.Cancelada;
        }

        spot.Estado = nuevoEstado;
        await dbContext.SaveChangesAsync(ct);

        return Ok(ApiResponse<SpotSummaryResponse>.Ok(MapToSummary(spot, spot.Propietario?.NombreCompleto ?? "Sin propietario")));
    }

    // PATCH /api/v1/spots/{id}/delegacion
    [Authorize(Roles = "PROPIETARIO,ADMIN,SUPER_ADMIN")]
    [HttpPatch("{id:guid}/delegacion")]
    [ProducesResponseType(typeof(ApiResponse<SpotSummaryResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> CambiarDelegacion(Guid id, [FromBody] UpdateDelegacionRequest request, CancellationToken ct)
    {
        var spot = await dbContext.PlazasParking
            .Include(s => s.Propietario)
            .FirstOrDefaultAsync(s => s.Id == id, ct);

        if (spot is null)
            return NotFound(ApiResponse.Fail("Plaza no encontrada."));

        if (!CanManageSpot(spot))
            return StatusCode(403, ApiResponse.Fail("No tienes permiso sobre esta plaza."));

        spot.DelegadaAGestor = request.DelegadaAGestor;
        await dbContext.SaveChangesAsync(ct);

        return Ok(ApiResponse<SpotSummaryResponse>.Ok(MapToSummary(spot, spot.Propietario?.NombreCompleto ?? "Sin propietario")));
    }

    // PUT /api/v1/spots/{id}/caracteristicas
    [HttpPut("{id:guid}/caracteristicas")]
    [ProducesResponseType(typeof(ApiResponse<CaracteristicasResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateCaracteristicas(Guid id, [FromBody] UpdateCaracteristicasRequest request, CancellationToken ct)
    {
        var spot = await dbContext.PlazasParking
            .Include(s => s.Caracteristicas)
            .FirstOrDefaultAsync(s => s.Id == id, ct);

        if (spot is null)
            return NotFound(ApiResponse.Fail("Plaza no encontrada."));

        if (!CanEditCaracteristicas(spot))
            return StatusCode(403, ApiResponse.Fail("No tienes permiso para editar las características de esta plaza."));

        var rol = User.FindFirstValue(ClaimTypes.Role);
        var isAdminOrGestor = rol is "ADMIN" or "GESTOR" or "SUPER_ADMIN";

        if (spot.Caracteristicas is null)
        {
            spot.Caracteristicas = new CaracteristicasPlaza(Guid.NewGuid()) { PlazaId = spot.Id };
            dbContext.CaracteristicasPlaza.Add(spot.Caracteristicas);
        }

        var c = spot.Caracteristicas;
        c.LargoCm = request.LargoCm;
        c.AnchoCm = request.AnchoCm;
        c.AltoCm = request.AltoCm;
        c.TiposVehiculoAceptados = request.TiposVehiculoAceptados;
        c.TipoAcceso = request.TipoAcceso;
        c.Planta = request.Planta;
        c.DescripcionAdicional = request.DescripcionAdicional;
        c.PlanoCoordenadasX = request.PlanoCoordenadasX;
        c.PlanoCoordenadasY = request.PlanoCoordenadasY;

        if (isAdminOrGestor && request.IndicacionesUbicacion is not null)
        {
            c.IndicacionesUbicacion = request.IndicacionesUbicacion;
            c.IndicacionesActualizadasPorId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        }

        await dbContext.SaveChangesAsync(ct);
        return Ok(ApiResponse<CaracteristicasResponse>.Ok(MapCaracteristicas(c)));
    }

    // POST /api/v1/spots/{id}/fotos
    [HttpPost("{id:guid}/fotos")]
    [Authorize(Roles = "ADMIN,PROPIETARIO,SUPER_ADMIN")]
    [ProducesResponseType(typeof(ApiResponse<FotoResponse>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> AddFoto(Guid id, [FromBody] CreateFotoRequest request, CancellationToken ct)
    {
        var spot = await dbContext.PlazasParking
            .Include(s => s.Fotos)
            .FirstOrDefaultAsync(s => s.Id == id, ct);

        if (spot is null)
            return NotFound(ApiResponse.Fail("Plaza no encontrada."));

        if (!CanManageSpot(spot))
            return StatusCode(403, ApiResponse.Fail("No tienes permiso sobre esta plaza."));

        if (spot.Fotos.Count >= 10)
            return UnprocessableEntity(ApiResponse.Fail("Se ha alcanzado el límite máximo de 10 fotos por plaza."));

        var orden = request.Orden ?? (spot.Fotos.Count > 0 ? spot.Fotos.Max(f => f.Orden) + 1 : 1);
        var foto = new FotoPlaza(Guid.NewGuid())
        {
            PlazaId = spot.Id,
            Url = request.Url,
            Descripcion = request.Descripcion,
            Orden = orden
        };

        dbContext.FotosPlaza.Add(foto);
        await dbContext.SaveChangesAsync(ct);

        return CreatedAtAction(nameof(GetById), new { id, version = "1" },
            ApiResponse<FotoResponse>.Ok(MapFoto(foto)));
    }

    // POST /api/v1/spots/{id}/fotos/upload
    [HttpPost("{id:guid}/fotos/upload")]
    [Authorize(Roles = "ADMIN,PROPIETARIO,SUPER_ADMIN")]
    [ProducesResponseType(typeof(ApiResponse<FotoResponse>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> UploadFoto(Guid id, IFormFile file, CancellationToken ct)
    {
        var spot = await dbContext.PlazasParking
            .Include(s => s.Fotos)
            .FirstOrDefaultAsync(s => s.Id == id, ct);

        if (spot is null)
            return NotFound(ApiResponse.Fail("Plaza no encontrada."));

        if (!CanManageSpot(spot))
            return StatusCode(403, ApiResponse.Fail("No tienes permiso sobre esta plaza."));

        if (spot.Fotos.Count >= 10)
            return UnprocessableEntity(ApiResponse.Fail("Se ha alcanzado el límite máximo de 10 fotos por plaza."));

        string[] allowedMimes = ["image/jpeg", "image/png", "image/webp"];
        if (!allowedMimes.Contains(file.ContentType.ToLowerInvariant()))
            return UnprocessableEntity(ApiResponse.Fail("Formato no permitido. Solo se aceptan imágenes JPEG, PNG o WebP."));

        var maxBytes = 10L * 1024 * 1024;
        if (file.Length > maxBytes)
            return UnprocessableEntity(ApiResponse.Fail("El fichero supera el tamaño máximo de 10 MB."));

        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
        var filename = $"{Guid.NewGuid()}{ext}";
        var slug = parkingContext.Slug ?? "default";

        await using var stream = file.OpenReadStream();
        var rutaRelativa = await fileStorage.SaveAsync(stream, slug, $"spots/{id}", filename, ct);

        var orden = spot.Fotos.Count > 0 ? spot.Fotos.Max(f => f.Orden) + 1 : 1;
        var foto = new FotoPlaza(Guid.NewGuid())
        {
            PlazaId = spot.Id,
            Url = $"/uploads/{rutaRelativa.Replace('\\', '/')}",
            Orden = orden
        };

        dbContext.FotosPlaza.Add(foto);
        await dbContext.SaveChangesAsync(ct);

        return CreatedAtAction(nameof(GetById), new { id, version = "1" },
            ApiResponse<FotoResponse>.Ok(MapFoto(foto)));
    }

    // DELETE /api/v1/spots/{id}/fotos/{fotoId}
    [HttpDelete("{id:guid}/fotos/{fotoId:guid}")]
    [Authorize(Roles = "ADMIN,PROPIETARIO,SUPER_ADMIN")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteFoto(Guid id, Guid fotoId, CancellationToken ct)
    {
        var spot = await dbContext.PlazasParking
            .FirstOrDefaultAsync(s => s.Id == id, ct);

        if (spot is null)
            return NotFound(ApiResponse.Fail("Plaza no encontrada."));

        if (!CanManageSpot(spot))
            return StatusCode(403, ApiResponse.Fail("No tienes permiso sobre esta plaza."));

        var foto = await dbContext.FotosPlaza
            .FirstOrDefaultAsync(f => f.Id == fotoId && f.PlazaId == id, ct);

        if (foto is null)
            return NotFound(ApiResponse.Fail("Foto no encontrada."));

        // Borrar fichero físico si es un upload local (/uploads/...)
        if (foto.Url.StartsWith("/uploads/"))
        {
            var rutaRelativa = foto.Url["/uploads/".Length..].Replace('/', Path.DirectorySeparatorChar);
            await fileStorage.DeleteAsync(rutaRelativa, ct);
        }

        dbContext.FotosPlaza.Remove(foto);
        await dbContext.SaveChangesAsync(ct);
        return NoContent();
    }

    // PUT /api/v1/spots/{id}/fotos/orden
    [HttpPut("{id:guid}/fotos/orden")]
    [Authorize(Roles = "ADMIN,PROPIETARIO,SUPER_ADMIN")]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ReordenarFotos(Guid id, [FromBody] ReordenarFotosRequest request, CancellationToken ct)
    {
        var spot = await dbContext.PlazasParking
            .FirstOrDefaultAsync(s => s.Id == id, ct);

        if (spot is null)
            return NotFound(ApiResponse.Fail("Plaza no encontrada."));

        if (!CanManageSpot(spot))
            return StatusCode(403, ApiResponse.Fail("No tienes permiso sobre esta plaza."));

        var fotos = await dbContext.FotosPlaza
            .Where(f => f.PlazaId == id)
            .ToListAsync(ct);

        foreach (var item in request.Items)
        {
            var foto = fotos.FirstOrDefault(f => f.Id == item.Id);
            if (foto is not null)
                foto.Orden = item.Orden;
        }

        await dbContext.SaveChangesAsync(ct);
        return Ok(ApiResponse.Ok());
    }

    // GET /api/v1/spots/{id}/anuncio-venta
    [HttpGet("{id:guid}/anuncio-venta")]
    [ProducesResponseType(typeof(ApiResponse<AnuncioVentaResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetAnuncioVenta(Guid id, CancellationToken ct)
    {
        var spot = await dbContext.PlazasParking
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == id, ct);

        if (spot is null)
            return NotFound(ApiResponse.Fail("Plaza no encontrada."));

        if (!CanReadSpot(spot))
            return StatusCode(403, ApiResponse.Fail("No tienes acceso a esta plaza."));

        var anuncio = await dbContext.AnunciosVenta
            .AsNoTracking()
            .FirstOrDefaultAsync(a => a.PlazaId == id && a.Estado == EstadoAnuncio.Activo, ct);

        if (anuncio is null)
            return NotFound(ApiResponse.Fail("No existe un anuncio de venta activo para esta plaza."));

        return Ok(ApiResponse<AnuncioVentaResponse>.Ok(MapAnuncio(anuncio)));
    }

    // PUT /api/v1/spots/{id}/anuncio-venta
    [HttpPut("{id:guid}/anuncio-venta")]
    [Authorize(Roles = "ADMIN,PROPIETARIO,SUPER_ADMIN")]
    [ProducesResponseType(typeof(ApiResponse<AnuncioVentaResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> UpdateAnuncioVenta(Guid id, [FromBody] UpdateAnuncioVentaRequest request, CancellationToken ct)
    {
        var spot = await dbContext.PlazasParking
            .FirstOrDefaultAsync(s => s.Id == id, ct);

        if (spot is null)
            return NotFound(ApiResponse.Fail("Plaza no encontrada."));

        if (!CanManageSpot(spot))
            return StatusCode(403, ApiResponse.Fail("No tienes permiso sobre esta plaza."));

        var anuncio = await dbContext.AnunciosVenta
            .FirstOrDefaultAsync(a => a.PlazaId == id && a.Estado == EstadoAnuncio.Activo, ct);

        if (anuncio is null)
            return UnprocessableEntity(ApiResponse.Fail("No existe un anuncio de venta activo. Solo se puede editar un anuncio activo."));

        anuncio.PrecioVenta = request.PrecioVenta;
        anuncio.VisibilidadPrecio = request.VisibilidadPrecio.ToUpperInvariant();
        anuncio.DescripcionVenta = request.DescripcionVenta;

        await dbContext.SaveChangesAsync(ct);
        return Ok(ApiResponse<AnuncioVentaResponse>.Ok(MapAnuncio(anuncio)));
    }

    // GET /api/v1/spots/{id}/anuncio-venta/historial
    [HttpGet("{id:guid}/anuncio-venta/historial")]
    [ProducesResponseType(typeof(ApiResponse<List<AnuncioVentaResponse>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAnuncioVentaHistorial(Guid id, CancellationToken ct)
    {
        var spot = await dbContext.PlazasParking
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == id, ct);

        if (spot is null)
            return NotFound(ApiResponse.Fail("Plaza no encontrada."));

        if (!CanReadSpot(spot))
            return StatusCode(403, ApiResponse.Fail("No tienes acceso a esta plaza."));

        var anuncios = await dbContext.AnunciosVenta
            .AsNoTracking()
            .Where(a => a.PlazaId == id)
            .OrderByDescending(a => a.CreatedAt)
            .Select(a => MapAnuncio(a))
            .ToListAsync(ct);

        return Ok(ApiResponse<List<AnuncioVentaResponse>>.Ok(anuncios));
    }

    // POST /api/v1/spots/{id}/transferencia
    [Authorize(Roles = "ADMIN,SUPER_ADMIN")]
    [HttpPost("{id:guid}/transferencia")]
    [ProducesResponseType(typeof(ApiResponse<TransferenciaResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Transferencia(Guid id, [FromBody] TransferenciaRequest request, CancellationToken ct)
    {
        var parkingId = parkingContext.ParkingId!.Value;

        // Exactly one of the two fields must be present
        if (request.NuevoPropietarioId is not null && request.NuevoPropietario is not null)
            return BadRequest(ApiResponse.Fail("Proporciona 'nuevoPropietarioId' o 'nuevoPropietario', no ambos."));
        if (request.NuevoPropietarioId is null && request.NuevoPropietario is null)
            return BadRequest(ApiResponse.Fail("Debes proporcionar 'nuevoPropietarioId' o los datos del nuevo propietario."));

        var spot = await dbContext.PlazasParking
            .Include(s => s.AnunciosVenta)
            .FirstOrDefaultAsync(s => s.Id == id && s.ParkingId == parkingId, ct);

        if (spot is null)
            return NotFound(ApiResponse.Fail("Plaza no encontrada."));

        if (spot.Estado != EstadoPlaza.EnVenta)
            return UnprocessableEntity(ApiResponse.Fail("La plaza no está en estado EN_VENTA."));

        var anuncioActivo = spot.AnunciosVenta.FirstOrDefault(a => a.Estado == EstadoAnuncio.Activo);
        if (anuncioActivo is null)
            return UnprocessableEntity(ApiResponse.Fail("La plaza no tiene un anuncio de venta activo."));

        // Resolve or create the new PropietarioProfile
        PropietarioProfile nuevoPropietario;

        if (request.NuevoPropietarioId is not null)
        {
            var perfil = await dbContext.Propietarios
                .FirstOrDefaultAsync(p => p.Id == request.NuevoPropietarioId && p.ParkingId == parkingId, ct);
            if (perfil is null)
                return UnprocessableEntity(ApiResponse.Fail("El nuevo propietario no existe en este parking."));
            nuevoPropietario = perfil;
        }
        else
        {
            var datos = request.NuevoPropietario!;
            if (await dbContext.Propietarios.AnyAsync(p => p.ParkingId == parkingId && p.Nif == datos.Nif, ct))
                return UnprocessableEntity(ApiResponse.Fail("Ya existe un propietario con ese NIF en este parking."));

            var usuarioExistente = await userManager.FindByEmailAsync(datos.Email);

            nuevoPropietario = new PropietarioProfile(Guid.NewGuid())
            {
                ParkingId = parkingId,
                UserId = usuarioExistente?.Id,
                NombreCompleto = datos.NombreCompleto,
                Nif = datos.Nif,
                Telefono = datos.Telefono,
                Email = datos.Email,
                Iban = datos.Iban,
                Direccion = datos.Direccion
            };
            dbContext.Propietarios.Add(nuevoPropietario);

            if (usuarioExistente is null)
            {
                var inviterId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
                var token = Guid.NewGuid();
                dbContext.InvitacionesRegistro.Add(new InvitacionRegistro(Guid.NewGuid())
                {
                    EmailDestino = datos.Email,
                    RolDestino = "PROPIETARIO",
                    ParkingId = parkingId,
                    InvitadoPorId = inviterId,
                    Token = token,
                    ExpiraEn = DateTime.UtcNow.AddHours(72)
                });
                await dbContext.SaveChangesAsync(ct);

                var inviter = await userManager.FindByIdAsync(inviterId);
                var frontendUrl = configuration["Frontend:BaseUrl"] ?? "https://aparkio.com";
                var invEmail = InvitationEmailBuilder.Build(
                    datos.Email, "PROPIETARIO", inviter?.FullName ?? "Administrador",
                    DateTime.UtcNow.AddHours(72), frontendUrl, token);
                try { await emailService.SendAsync(invEmail, ct); }
                catch (Exception ex) { logger.LogWarning(ex, "Email de invitación de propietario en transferencia no enviado — continuando."); }
            }
        }

        // Atomic transfer
        spot.PropietarioId = nuevoPropietario.Id;
        spot.Estado = EstadoPlaza.Disponible;
        anuncioActivo.Estado = EstadoAnuncio.Vendida;

        // Link ContactoInteresCompra if provided
        if (request.ContactoInteresId is not null)
        {
            var contacto = await dbContext.ContactosInteresCompra
                .FirstOrDefaultAsync(c => c.Id == request.ContactoInteresId && c.AnuncioVentaId == anuncioActivo.Id, ct);
            if (contacto is not null && contacto.Estado == EstadoContacto.Pendiente)
                contacto.Estado = EstadoContacto.Contactado;
        }

        await dbContext.SaveChangesAsync(ct);

        return Ok(ApiResponse<TransferenciaResponse>.Ok(new TransferenciaResponse(
            spot.Id, nuevoPropietario.Id, anuncioActivo.Id, anuncioActivo.Estado, spot.Estado)));
    }

    // GET /api/v1/spots/{id}/anuncio-venta/contactos
    [Authorize(Roles = "ADMIN,SUPER_ADMIN")]
    [HttpGet("{id:guid}/anuncio-venta/contactos")]
    [ProducesResponseType(typeof(ApiResponse<List<ContactoInteresCompraResponse>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetContactosInteres(Guid id, CancellationToken ct)
    {
        var parkingId = parkingContext.ParkingId!.Value;

        var anuncio = await dbContext.AnunciosVenta
            .AsNoTracking()
            .FirstOrDefaultAsync(a => a.PlazaId == id && a.Estado == EstadoAnuncio.Activo, ct);

        if (anuncio is null)
        {
            var exists = await dbContext.PlazasParking
                .AnyAsync(s => s.Id == id && s.ParkingId == parkingId, ct);
            return exists
                ? NotFound(ApiResponse.Fail("La plaza no tiene un anuncio de venta activo."))
                : NotFound(ApiResponse.Fail("Plaza no encontrada."));
        }

        var contactos = await dbContext.ContactosInteresCompra
            .AsNoTracking()
            .Where(c => c.AnuncioVentaId == anuncio.Id)
            .OrderByDescending(c => c.CreatedAt)
            .ToListAsync(ct);

        var result = contactos.Select(c => new ContactoInteresCompraResponse(
            c.Id, c.AnuncioVentaId, c.Nombre, c.Email, c.Telefono, c.Mensaje, c.Estado, c.CreatedAt)).ToList();

        return Ok(ApiResponse<List<ContactoInteresCompraResponse>>.Ok(result));
    }

    // --- Helpers de autorización ---

    private bool CanReadSpot(PlazaParking spot)
    {
        var role = User.FindFirstValue(ClaimTypes.Role);
        if (role is "SUPER_ADMIN" or "ADMIN" or "GESTOR") return true;
        if (role is "PROPIETARIO")
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            return spot.Propietario?.UserId == userId ||
                   dbContext.Propietarios.Any(p => p.Id == spot.PropietarioId && p.UserId == userId);
        }
        return false;
    }

    private bool CanManageSpot(PlazaParking spot)
    {
        var role = User.FindFirstValue(ClaimTypes.Role);
        if (role is "SUPER_ADMIN" or "ADMIN") return true;
        if (role is "GESTOR") return spot.DelegadaAGestor;
        if (role is "PROPIETARIO")
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            return spot.Propietario?.UserId == userId ||
                   dbContext.Propietarios.Any(p => p.Id == spot.PropietarioId && p.UserId == userId);
        }
        return false;
    }

    private bool CanChangeEstado(PlazaParking spot)
    {
        var role = User.FindFirstValue(ClaimTypes.Role);
        if (role is "SUPER_ADMIN" or "ADMIN") return true;
        if (role is "GESTOR") return spot.DelegadaAGestor;
        if (role is "PROPIETARIO")
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            return spot.Propietario?.UserId == userId ||
                   dbContext.Propietarios.Any(p => p.Id == spot.PropietarioId && p.UserId == userId);
        }
        return false;
    }

    private bool CanEditCaracteristicas(PlazaParking spot)
    {
        var role = User.FindFirstValue(ClaimTypes.Role);
        if (role is "SUPER_ADMIN" or "ADMIN") return true;
        if (role is "GESTOR") return spot.DelegadaAGestor;
        if (role is "PROPIETARIO")
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            return spot.Propietario?.UserId == userId ||
                   dbContext.Propietarios.Any(p => p.Id == spot.PropietarioId && p.UserId == userId);
        }
        return false;
    }

    // --- Mappers ---

    private static SpotCatalogoResponse MapToCatalogo(PlazaParking s)
    {
        var c = s.Caracteristicas;
        var tipos = c?.TiposVehiculoAceptados?
            .Split('|', StringSplitOptions.RemoveEmptyEntries) ?? [];
        var fotos = s.Fotos.Select(f => f.Url).ToArray();
        var fotoUrl = fotos.FirstOrDefault();
        var anuncio = s.AnunciosVenta.FirstOrDefault();
        return new SpotCatalogoResponse(
            s.Id, s.NumeroPlaza, s.Estado,
            c?.Planta, c?.LargoCm, c?.AnchoCm, c?.AltoCm,
            tipos, c?.TipoAcceso, c?.DescripcionAdicional,
            fotoUrl, fotos,
            anuncio?.VisibilidadPrecio == EstadoAnuncio.VisibilidadPublico ? anuncio.PrecioVenta : null,
            anuncio?.VisibilidadPrecio,
            anuncio?.Id);
    }

    // GET /api/v1/spots/bulk/preview?desde&hasta&planta  [ADMIN]
    [HttpGet("bulk/preview")]
    [Authorize(Roles = "ADMIN")]
    [ProducesResponseType(typeof(ApiResponse<BulkPreviewResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> PreviewBulk(
        [FromQuery] int desde,
        [FromQuery] int hasta,
        [FromQuery] int? planta,
        CancellationToken ct)
    {
        var parkingId = parkingContext.ParkingId;
        if (parkingId is null) return NotFound(ApiResponse.Fail("Parking no encontrado."));

        if (desde < 1 || hasta < desde)
            return UnprocessableEntity(ApiResponse.Fail("El rango debe ser válido (desde ≥ 1, hasta ≥ desde)."));
        if (hasta - desde + 1 > 500)
            return UnprocessableEntity(ApiResponse.Fail("El rango no puede superar 500 plazas."));

        var parking = await dbContext.Parkings.AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == parkingId.Value, ct);
        if (parking is null) return NotFound(ApiResponse.Fail("Parking no encontrado."));

        var numerosGenerados = Enumerable.Range(desde, hasta - desde + 1)
            .Select(n => FormatearNumeroPlaza(n, parking))
            .ToList();

        var existentes = await dbContext.PlazasParking.AsNoTracking()
            .Where(s => s.ParkingId == parkingId.Value && numerosGenerados.Contains(s.NumeroPlaza))
            .Select(s => s.NumeroPlaza)
            .ToListAsync(ct);

        var colisiones = existentes.ToHashSet();
        var aCrear = numerosGenerados.Where(n => !colisiones.Contains(n)).ToList();

        return Ok(ApiResponse<BulkPreviewResponse>.Ok(new BulkPreviewResponse(aCrear, existentes)));
    }

    // POST /api/v1/spots/bulk  [ADMIN]
    [HttpPost("bulk")]
    [Authorize(Roles = "ADMIN")]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> CreateBulk(
        [FromBody] BulkCreateRequest request,
        CancellationToken ct)
    {
        var parkingId = parkingContext.ParkingId;
        if (parkingId is null) return NotFound(ApiResponse.Fail("Parking no encontrado."));

        if (request.Desde < 1 || request.Hasta < request.Desde)
            return UnprocessableEntity(ApiResponse.Fail("El rango debe ser válido (desde ≥ 1, hasta ≥ desde)."));
        if (request.Hasta - request.Desde + 1 > 500)
            return UnprocessableEntity(ApiResponse.Fail("El rango no puede superar 500 plazas."));

        var parking = await dbContext.Parkings.AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == parkingId.Value, ct);
        if (parking is null) return NotFound(ApiResponse.Fail("Parking no encontrado."));

        var numerosGenerados = Enumerable.Range(request.Desde, request.Hasta - request.Desde + 1)
            .Select(n => FormatearNumeroPlaza(n, parking))
            .ToList();

        var existentesLista = await dbContext.PlazasParking.AsNoTracking()
            .Where(s => s.ParkingId == parkingId.Value && numerosGenerados.Contains(s.NumeroPlaza))
            .Select(s => s.NumeroPlaza)
            .ToListAsync(ct);
        var existentes = existentesLista.ToHashSet();

        var nuevas = numerosGenerados.Where(n => !existentes.Contains(n)).ToList();

        foreach (var numero in nuevas)
        {
            var plaza = new PlazaParking(Guid.NewGuid())
            {
                ParkingId = parkingId.Value,
                NumeroPlaza = numero,
                Estado = EstadoPlaza.Disponible,
                FlexHabilitada = false,
                DelegadaAGestor = false
            };
            if (request.Planta.HasValue)
            {
                plaza.Caracteristicas = new CaracteristicasPlaza(Guid.NewGuid())
                {
                    PlazaId = plaza.Id,
                    Planta = request.Planta.Value
                };
            }
            dbContext.PlazasParking.Add(plaza);
        }

        await dbContext.SaveChangesAsync(ct);

        return Ok(ApiResponse<object>.Ok(new { creadas = nuevas.Count, saltadas = existentes.Count }));
    }

    private static SpotSummaryResponse MapToSummary(PlazaParking s, string nombrePropietario, string? inquilinoId = null, string? nombreInquilino = null)
    {
        var tipos = s.Caracteristicas?.TiposVehiculoAceptados
            ?.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .ToList();
        return new(s.Id, s.NumeroPlaza, s.Estado, s.FlexHabilitada, s.DelegadaAGestor,
            s.PropietarioId, nombrePropietario, s.CreatedAt, inquilinoId, nombreInquilino,
            s.Caracteristicas?.Planta, s.Caracteristicas?.LargoCm, s.Caracteristicas?.AnchoCm, tipos);
    }

    private static SpotResponse MapToResponse(PlazaParking s) =>
        new(s.Id, s.ParkingId, s.PropietarioId, s.Propietario?.NombreCompleto ?? string.Empty,
            s.NumeroPlaza, s.Estado, s.FlexHabilitada, s.DelegadaAGestor,
            s.Caracteristicas is null ? null : MapCaracteristicas(s.Caracteristicas),
            s.Fotos.Select(MapFoto).ToList(),
            s.CreatedAt, s.UpdatedAt);

    private static CaracteristicasResponse MapCaracteristicas(CaracteristicasPlaza c) =>
        new(c.PlazaId, c.LargoCm, c.AnchoCm, c.AltoCm, c.TiposVehiculoAceptados, c.TipoAcceso,
            c.Planta, c.DescripcionAdicional, c.IndicacionesUbicacion,
            c.IndicacionesActualizadasPorId, c.PlanoCoordenadasX, c.PlanoCoordenadasY);

    private static FotoResponse MapFoto(FotoPlaza f) =>
        new(f.Id, f.PlazaId, f.Url, f.Descripcion, f.Orden, f.CreatedAt);

    private static AnuncioVentaResponse MapAnuncio(AnuncioVenta a) =>
        new(a.Id, a.PlazaId, a.PrecioVenta, a.VisibilidadPrecio, a.DescripcionVenta,
            a.Estado, a.CreatedAt, a.UpdatedAt);

    internal static string FormatearNumeroPlaza(int numero, ParkingHub.Domain.Parkings.Parking parking)
    {
        var prefijo = parking.PrefijoPlaza ?? "";
        var sep = parking.SeparadorPlaza ?? "";
        var numStr = parking.DigitosPlaza > 0
            ? numero.ToString().PadLeft(parking.DigitosPlaza, '0')
            : numero.ToString();
        return prefijo == "" ? numStr : $"{prefijo}{sep}{numStr}";
    }
}
