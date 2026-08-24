using ParkingHub.SharedKernel;

namespace ParkingHub.Domain.Spots;

public class PlazaParking : AuditableEntity
{
    protected PlazaParking() { }

    public PlazaParking(Guid id) => Id = id;

    public Guid ParkingId { get; set; }
    public Guid PropietarioId { get; set; }
    public string NumeroPlaza { get; set; } = string.Empty;
    public string Estado { get; set; } = EstadoPlaza.Disponible;
    public bool FlexHabilitada { get; set; } = false;
    public bool DelegadaAGestor { get; set; } = false;

    public PropietarioProfile Propietario { get; set; } = null!;
    public CaracteristicasPlaza? Caracteristicas { get; set; }
    public ICollection<FotoPlaza> Fotos { get; set; } = [];
    public ICollection<AnuncioVenta> AnunciosVenta { get; set; } = [];
}

public static class EstadoPlaza
{
    public const string Disponible = "DISPONIBLE";
    public const string EnVenta = "EN_VENTA";
    public const string Alquilada = "ALQUILADA";
    public const string UsoPropio = "USO_PROPIO";
    public const string OcupadaFlex = "OCUPADA_FLEX";
    public const string Mantenimiento = "MANTENIMIENTO";

    private static readonly Dictionary<string, string[]> TransicionesValidas = new()
    {
        [Disponible]    = [EnVenta, Mantenimiento, UsoPropio],
        [EnVenta]       = [Disponible, Mantenimiento],
        [UsoPropio]     = [Disponible],
        [Mantenimiento] = [Disponible],
        [Alquilada]     = [Disponible, Mantenimiento],
        [OcupadaFlex]   = [Disponible],
    };

    public static bool EsTransicionValida(string desde, string hacia) =>
        TransicionesValidas.TryGetValue(desde, out var validos) && validos.Contains(hacia);
}
