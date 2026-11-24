using FluentAssertions;
using ParkingHub.Domain.Garita;

namespace ParkingHub.Tests.Unit.Domain;

public class VisitaGaritaTests
{
    [Fact]
    public void VisitaGarita_Estado_Inicial_Es_Programada()
    {
        var visita = new VisitaGarita(Guid.NewGuid())
        {
            ParkingId = Guid.NewGuid(),
            FranjaGaritaId = Guid.NewGuid(),
            InquilinoId = "user-1",
            CreadaEn = DateTime.UtcNow
        };

        visita.Estado.Should().Be(EstadoVisitaGarita.Programada);
    }

    [Fact]
    public void VisitaGarita_Puede_Cancelarse_Cambiando_Estado()
    {
        var visita = new VisitaGarita(Guid.NewGuid())
        {
            ParkingId = Guid.NewGuid(),
            FranjaGaritaId = Guid.NewGuid(),
            InquilinoId = "user-1",
            CreadaEn = DateTime.UtcNow,
            Estado = EstadoVisitaGarita.Programada
        };

        visita.Estado = EstadoVisitaGarita.Cancelada;

        visita.Estado.Should().Be(EstadoVisitaGarita.Cancelada);
    }

    [Fact]
    public void VisitaGarita_PagoAlquilerId_Es_Opcional()
    {
        var visitaSinPago = new VisitaGarita(Guid.NewGuid())
        {
            ParkingId = Guid.NewGuid(),
            FranjaGaritaId = Guid.NewGuid(),
            InquilinoId = "user-1",
            CreadaEn = DateTime.UtcNow
        };

        visitaSinPago.PagoAlquilerId.Should().BeNull();

        var pagoId = Guid.NewGuid();
        var visitaConPago = new VisitaGarita(Guid.NewGuid())
        {
            ParkingId = Guid.NewGuid(),
            FranjaGaritaId = Guid.NewGuid(),
            InquilinoId = "user-1",
            CreadaEn = DateTime.UtcNow,
            PagoAlquilerId = pagoId
        };

        visitaConPago.PagoAlquilerId.Should().Be(pagoId);
    }
}
