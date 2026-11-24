using ParkingHub.Domain.Parkings;
using ParkingHub.SharedKernel;

namespace ParkingHub.Domain.Spots;

public class Turno : BaseEntity<Guid>
{
    protected Turno() { }

    public Turno(Guid id) => Id = id;

    public Guid ParkingId { get; set; }
    public string GestorId { get; set; } = string.Empty;
    public DateTime FechaInicio { get; set; }
    public DateTime? FechaFin { get; set; }
    public string Estado { get; set; } = EstadoTurno.Activo;
    public string TipoTurno { get; set; } = TipoTurnoEnum.Gestion;
    public decimal? EfectivoCobrado { get; set; }
    public decimal? EfectivoEntregadoPropietarios { get; set; }
    public decimal? EfectivoEnCajaCierre { get; set; }
    public string? NotasCierre { get; set; }

    public bool PuedeCerrarse() => Estado == EstadoTurno.Activo;

    public decimal CalcularEfectivoEnCaja(decimal cobrado, decimal entregado) => cobrado - entregado;

    public Parking Parking { get; set; } = null!;
}

public static class EstadoTurno
{
    public const string Activo = "ACTIVO";
    public const string Cerrado = "CERRADO";
}

public static class TipoTurnoEnum
{
    public const string Gestion = "GESTION";
    public const string Vigilancia = "VIGILANCIA";
}
