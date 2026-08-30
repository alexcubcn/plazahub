using ParkingHub.SharedKernel;

namespace ParkingHub.Domain.Parkings;

public class Parking : AuditableEntity
{
    protected Parking() { }

    public Parking(Guid id) => Id = id;

    public string Slug { get; set; } = string.Empty;
    public string? DominioCustom { get; set; }
    public string Plan { get; set; } = "ESTANDAR";
    public string? AdminId { get; set; }
    public string Estado { get; set; } = "ACTIVO";
    public List<int> Plantas { get; set; } = [];
    public decimal? AlturaMaximaMetros { get; set; }
    public decimal? AnchoMaximoMetros { get; set; }
    public string? PrefijoPlaza { get; set; }
    public string? SeparadorPlaza { get; set; }
    public int DigitosPlaza { get; set; } = 0;
}
