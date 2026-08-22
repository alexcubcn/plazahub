## Why

Con los contratos de alquiler activos (Change 8) y los turnos del gestor operativos (Change 9), el siguiente paso crítico es registrar y controlar el flujo de pagos mensuales: el sistema necesita saber qué inquilinos han pagado, cómo, cuándo, y que el propietario ha recibido ese dinero. Sin esto no hay trazabilidad financiera ni base para recibos.

## What Changes

- Nueva entidad `PagoAlquiler` con dos flujos de estado según método de pago:
  - **EFECTIVO**: `PENDIENTE → EN_GARITA → ENTREGADO_PROPIETARIO`
  - **BIZUM_MANUAL**: `PENDIENTE → NOTIFICADO_POR_INQUILINO → CONFIRMADO`
- Creación manual de pagos por ADMIN/GESTOR (un pago por contrato por período mensual).
- Campo `stripe_payment_id` (nullable) reservado para integración futura.
- Endpoints CRUD: crear, listar, detalle, transición de estado.
- Generación de recibo PDF por pago confirmado/entregado (`GET /api/v1/pagos/{id}/recibo`).
- Restricción: solo un `PagoAlquiler` por `(contrato_id, periodo)` — índice único parcial.

## Capabilities

### New Capabilities

- `rental-payments`: ciclo de vida de `PagoAlquiler` — creación, estados por método, recibo PDF.

### Modified Capabilities

- `gestor-shifts`: añadir escenario que documenta que los pagos EN_GARITA son visibles desde el turno activo (enlace conceptual; sin cambio de entidad en este change).

## Impact

- Nueva tabla `PagosAlquiler` con migración EF Core.
- Nuevo paquete NuGet: `QuestPDF` para generación de recibos PDF.
- Nuevo `PagosAlquilerController`.
- Roles afectados: GESTOR y ADMIN crean y transicionan estados; INQUILINO consulta sus pagos y descarga recibos; PROPIETARIO consulta pagos de sus plazas.
