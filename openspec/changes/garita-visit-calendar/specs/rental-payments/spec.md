## ADDED Requirements

### Requirement: Visita previa indicativa antes de marcar EN_GARITA
El sistema SHALL permitir que una `VisitaGarita` referencia opcionalmente un `PagoAlquiler` concreto (campo `pago_alquiler_id` nullable en `VisitaGarita`). Esto permite al Gestor correlacionar qué pago se cobró en cada visita, pero no es obligatorio.

#### Scenario: Inquilino asocia su visita a un pago pendiente
- **WHEN** un Inquilino crea una `VisitaGarita` e incluye el campo `pago_alquiler_id` con el Id de su pago PENDIENTE
- **THEN** el sistema SHALL crear la visita con la referencia al pago y devolver 201

#### Scenario: Inquilino crea visita sin asociar un pago
- **WHEN** un Inquilino crea una `VisitaGarita` sin el campo `pago_alquiler_id`
- **THEN** el sistema SHALL crear la visita igualmente; la asociación al pago es opcional

#### Scenario: Gestor ve visitas con pagos referenciados al cobrar
- **WHEN** un Gestor consulta `GET /api/v1/garita/visitas?fecha={hoy}` y una visita tiene `pago_alquiler_id` no nulo
- **THEN** la respuesta SHALL incluir el estado actual del `PagoAlquiler` referenciado y el importe del contrato, para facilitar la verificación del efectivo recibido
