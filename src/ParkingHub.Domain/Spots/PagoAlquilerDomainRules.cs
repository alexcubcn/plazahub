namespace ParkingHub.Domain.Spots;

public static class PagoAlquilerDomainRules
{
    // Returns true if the state transition is valid for the given payment method.
    // This is a pure domain rule - no role or authorization checks.
    public static bool EsTransicionValida(string metodo, string estadoActual, string nuevoEstado) =>
        metodo switch
        {
            MetodoPago.Efectivo => nuevoEstado switch
            {
                EstadoPago.EnGarita => estadoActual == EstadoPago.Pendiente,
                EstadoPago.EntregadoPropietario => estadoActual == EstadoPago.EnGarita,
                _ => false
            },
            MetodoPago.BizumPropietario or MetodoPago.BizumParking => nuevoEstado switch
            {
                EstadoPago.NotificadoPorInquilino => estadoActual == EstadoPago.Pendiente,
                EstadoPago.Confirmado => estadoActual == EstadoPago.NotificadoPorInquilino,
                _ => false
            },
            _ => false
        };
}
