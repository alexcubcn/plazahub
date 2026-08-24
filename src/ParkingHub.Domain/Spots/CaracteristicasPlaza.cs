using ParkingHub.SharedKernel;

namespace ParkingHub.Domain.Spots;

public class CaracteristicasPlaza : BaseEntity<Guid>
{
    protected CaracteristicasPlaza() { }

    public CaracteristicasPlaza(Guid id) => Id = id;

    public Guid PlazaId { get; set; }
    public int? LargoCm { get; set; }
    public int? AnchoCm { get; set; }
    public int? AltoCm { get; set; }
    public string? TiposVehiculoAceptados { get; set; }
    public string? TipoAcceso { get; set; }
    public int? Planta { get; set; }
    public string? DescripcionAdicional { get; set; }
    public string? IndicacionesUbicacion { get; set; }
    public string? IndicacionesActualizadasPorId { get; set; }
    public decimal? PlanoCoordenadasX { get; set; }
    public decimal? PlanoCoordenadasY { get; set; }

    public PlazaParking Plaza { get; set; } = null!;
}
