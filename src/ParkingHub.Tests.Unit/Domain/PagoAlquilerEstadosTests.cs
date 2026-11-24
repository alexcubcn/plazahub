using FluentAssertions;
using ParkingHub.Domain.Spots;

namespace ParkingHub.Tests.Unit.Domain;

public class PagoAlquilerEstadosTests
{
    // ── EFECTIVO ──────────────────────────────────────────────────────────────

    [Fact]
    public void Efectivo_Transicion_Pendiente_A_EnGarita_Debe_Ser_Valida()
    {
        var resultado = PagoAlquilerDomainRules.EsTransicionValida(
            MetodoPago.Efectivo, EstadoPago.Pendiente, EstadoPago.EnGarita);

        resultado.Should().BeTrue();
    }

    [Fact]
    public void Efectivo_Transicion_EnGarita_A_EntregadoPropietario_Debe_Ser_Valida()
    {
        var resultado = PagoAlquilerDomainRules.EsTransicionValida(
            MetodoPago.Efectivo, EstadoPago.EnGarita, EstadoPago.EntregadoPropietario);

        resultado.Should().BeTrue();
    }

    [Fact]
    public void Efectivo_Saltar_Estado_Pendiente_A_EntregadoPropietario_No_Valido()
    {
        var resultado = PagoAlquilerDomainRules.EsTransicionValida(
            MetodoPago.Efectivo, EstadoPago.Pendiente, EstadoPago.EntregadoPropietario);

        resultado.Should().BeFalse();
    }

    [Fact]
    public void Efectivo_No_Puede_Usar_Estado_NotificadoPorInquilino()
    {
        var resultado = PagoAlquilerDomainRules.EsTransicionValida(
            MetodoPago.Efectivo, EstadoPago.Pendiente, EstadoPago.NotificadoPorInquilino);

        resultado.Should().BeFalse();
    }

    // ── BIZUM_PROPIETARIO ─────────────────────────────────────────────────────

    [Fact]
    public void BizumPropietario_Transicion_Pendiente_A_Notificado_Valida()
    {
        var resultado = PagoAlquilerDomainRules.EsTransicionValida(
            MetodoPago.BizumPropietario, EstadoPago.Pendiente, EstadoPago.NotificadoPorInquilino);

        resultado.Should().BeTrue();
    }

    [Fact]
    public void BizumPropietario_Transicion_Notificado_A_Confirmado_Valida()
    {
        var resultado = PagoAlquilerDomainRules.EsTransicionValida(
            MetodoPago.BizumPropietario, EstadoPago.NotificadoPorInquilino, EstadoPago.Confirmado);

        resultado.Should().BeTrue();
    }

    [Fact]
    public void BizumPropietario_No_Puede_Usar_Estado_EnGarita()
    {
        var resultado = PagoAlquilerDomainRules.EsTransicionValida(
            MetodoPago.BizumPropietario, EstadoPago.Pendiente, EstadoPago.EnGarita);

        resultado.Should().BeFalse();
    }

    [Fact]
    public void BizumPropietario_No_Puede_Saltar_A_Confirmado_Desde_Pendiente()
    {
        var resultado = PagoAlquilerDomainRules.EsTransicionValida(
            MetodoPago.BizumPropietario, EstadoPago.Pendiente, EstadoPago.Confirmado);

        resultado.Should().BeFalse();
    }

    // ── BIZUM_PARKING ─────────────────────────────────────────────────────────

    [Fact]
    public void BizumParking_Transicion_Pendiente_A_Notificado_Valida()
    {
        var resultado = PagoAlquilerDomainRules.EsTransicionValida(
            MetodoPago.BizumParking, EstadoPago.Pendiente, EstadoPago.NotificadoPorInquilino);

        resultado.Should().BeTrue();
    }

    [Fact]
    public void BizumParking_Transicion_Notificado_A_Confirmado_Valida()
    {
        var resultado = PagoAlquilerDomainRules.EsTransicionValida(
            MetodoPago.BizumParking, EstadoPago.NotificadoPorInquilino, EstadoPago.Confirmado);

        resultado.Should().BeTrue();
    }

    [Fact]
    public void BizumParking_No_Puede_Usar_Estado_EnGarita()
    {
        var resultado = PagoAlquilerDomainRules.EsTransicionValida(
            MetodoPago.BizumParking, EstadoPago.Pendiente, EstadoPago.EnGarita);

        resultado.Should().BeFalse();
    }
}
