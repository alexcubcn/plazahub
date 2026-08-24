using ParkingHub.SharedKernel;

namespace ParkingHub.Domain.Spots;

public class ContactoInteresCompra : BaseEntity<Guid>
{
    protected ContactoInteresCompra() { }

    public ContactoInteresCompra(Guid id) => Id = id;

    public Guid AnuncioVentaId { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Telefono { get; set; } = string.Empty;
    public string? Mensaje { get; set; }
    public string Estado { get; set; } = EstadoContacto.Pendiente;

    public AnuncioVenta Anuncio { get; set; } = null!;
}

public static class EstadoContacto
{
    public const string Pendiente = "PENDIENTE";
    public const string Contactado = "CONTACTADO";
    public const string Descartado = "DESCARTADO";
}
