using ParkingHub.SharedKernel;

namespace ParkingHub.Domain.Community;

public class GastoComunidad : BaseEntity<Guid>
{
    protected GastoComunidad() { }

    public GastoComunidad(Guid id) => Id = id;

    public Guid ParkingId { get; set; }
    public Guid CategoriaId { get; set; }
    public decimal Importe { get; set; }
    public DateTime Fecha { get; set; }
    public string Descripcion { get; set; } = string.Empty;
    public string? Proveedor { get; set; }
    public bool EsRecurrente { get; set; }
    public string? DocumentoUrl { get; set; }
    public string? CreadoPorId { get; set; }

    public CategoriaGasto? Categoria { get; set; }
}
