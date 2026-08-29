namespace ParkingHub.Application.Contracts;

public record ResumenFinancieroResponse(
    decimal IngresosAlquilerMesActual,
    decimal CuotasRecaudadasMesActual,
    int TotalMorosos,
    decimal ImporteMorosos,
    int ContratosActivos,
    string? IbanComunidad,
    int PagosComunidadPendientes,
    int PagosComunidadPagados,
    int PagosComunidadMorosos,
    decimal TotalGastosMesActual,
    decimal SaldoFondoMesActual
);

public record TurnoResumenResponse(
    Guid Id,
    string GestorNombre,
    DateTime FechaInicio,
    DateTime FechaFin,
    decimal EfectivoCobrado,
    decimal EfectivoEntregadoPropietarios,
    decimal EfectivoEnCajaCierre
);

public record OcupacionPlazasResponse(
    int Total,
    int Disponibles,
    int Alquiladas,
    int EnVenta,
    int UsoPropio,
    int Mantenimiento,
    decimal PorcentajeOcupacion
);

public record SerieTemporalPoint(
    string Periodo,
    decimal Importe,
    int Cantidad
);

public record SerieTemporalResponse(
    string Tipo,
    List<SerieTemporalPoint> Puntos
);

public static class TipoSerie
{
    public const string IngresosAlquiler = "INGRESOS_ALQUILER";
    public const string CuotasRecaudadas = "CUOTAS_RECAUDADAS";
    public const string MorososAcumulados = "MOROSOS_ACUMULADOS";

    public static readonly string[] Validos = [IngresosAlquiler, CuotasRecaudadas, MorososAcumulados];
}
