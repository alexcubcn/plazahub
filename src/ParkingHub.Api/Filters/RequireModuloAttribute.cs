using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.EntityFrameworkCore;
using ParkingHub.Api.Models;
using ParkingHub.Application.Contracts;
using ParkingHub.Infrastructure.Persistence;

namespace ParkingHub.Api.Filters;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
public class RequireModuloAttribute(string modulo) : Attribute, IAsyncActionFilter
{
    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        var parkingContext = context.HttpContext.RequestServices
            .GetRequiredService<ICurrentParkingContext>();

        if (parkingContext.ParkingId is null)
        {
            context.Result = new ObjectResult(ApiResponse.Fail("No se pudo determinar el parking actual."))
                { StatusCode = StatusCodes.Status403Forbidden };
            return;
        }

        var db = context.HttpContext.RequestServices.GetRequiredService<AppDbContext>();
        var activo = await db.ModulosParking
            .AsNoTracking()
            .AnyAsync(m => m.ParkingId == parkingContext.ParkingId && m.Modulo == modulo && m.Activo);

        if (!activo)
        {
            context.Result = new ObjectResult(ApiResponse.Fail("Este módulo no está activo para este parking."))
                { StatusCode = StatusCodes.Status403Forbidden };
            return;
        }

        await next();
    }
}
