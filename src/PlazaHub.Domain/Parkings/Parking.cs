using PlazaHub.SharedKernel;

namespace PlazaHub.Domain.Parkings;

public class Parking : AuditableEntity
{
    protected Parking() { }

    public Parking(Guid id) => Id = id;

    public string Slug { get; set; } = string.Empty;
    public string? DominioCustom { get; set; }
    public string Plan { get; set; } = "ESTANDAR";
    public string AdminId { get; set; } = string.Empty;
    public List<int> Plantas { get; set; } = [];
}
