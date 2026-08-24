using ParkingHub.SharedKernel;

namespace ParkingHub.Domain.Spots;

public class AnuncioVenta : BaseEntity<Guid>
{
    protected AnuncioVenta() { }

    public AnuncioVenta(Guid id) => Id = id;

    public Guid PlazaId { get; set; }
    public decimal? PrecioVenta { get; set; }
    public string VisibilidadPrecio { get; set; } = EstadoAnuncio.VisibilidadConsultar;
    public string? DescripcionVenta { get; set; }
    public string Estado { get; set; } = EstadoAnuncio.Activo;

    public PlazaParking Plaza { get; set; } = null!;
}

public static class EstadoAnuncio
{
    public const string Activo = "ACTIVO";
    public const string Vendida = "VENDIDA";
    public const string Cancelada = "CANCELADA";

    public const string VisibilidadPublico = "PUBLICO";
    public const string VisibilidadConsultar = "CONSULTAR";
}
