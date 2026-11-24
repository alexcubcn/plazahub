using FluentAssertions;
using ParkingHub.Domain.Spots;

namespace ParkingHub.Tests.Unit.Domain;

public class TurnoTests
{
    [Fact]
    public void Turno_Activo_Puede_Cerrarse()
    {
        var turno = new Turno(Guid.NewGuid()) { Estado = EstadoTurno.Activo };

        turno.PuedeCerrarse().Should().BeTrue();
    }

    [Fact]
    public void Turno_Cerrado_No_Puede_Cerrarse()
    {
        var turno = new Turno(Guid.NewGuid()) { Estado = EstadoTurno.Cerrado };

        turno.PuedeCerrarse().Should().BeFalse();
    }

    [Fact]
    public void CierreTurno_Calcula_EfectivoEnCaja_Correctamente()
    {
        var turno = new Turno(Guid.NewGuid()) { Estado = EstadoTurno.Activo };

        var enCaja = turno.CalcularEfectivoEnCaja(cobrado: 350m, entregado: 200m);

        enCaja.Should().Be(150m);
    }

    [Fact]
    public void CierreTurno_EfectivoEnCaja_Puede_Ser_Negativo_Si_Entregado_Mayor_Que_Cobrado()
    {
        var turno = new Turno(Guid.NewGuid()) { Estado = EstadoTurno.Activo };

        var enCaja = turno.CalcularEfectivoEnCaja(cobrado: 100m, entregado: 150m);

        enCaja.Should().Be(-50m);
    }

    [Fact]
    public void CierreTurno_EfectivoEnCaja_Cero_Cuando_Todo_Entregado()
    {
        var turno = new Turno(Guid.NewGuid()) { Estado = EstadoTurno.Activo };

        var enCaja = turno.CalcularEfectivoEnCaja(cobrado: 200m, entregado: 200m);

        enCaja.Should().Be(0m);
    }
}
