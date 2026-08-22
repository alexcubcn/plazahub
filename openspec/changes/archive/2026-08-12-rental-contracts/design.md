## Context

Con Change 7 (`rental-request-flow`) la `SolicitudAlquiler` puede quedar `APROBADA` y el futuro inquilino tiene cuenta activa. Falta la entidad que formaliza la relación: el `ContratoAlquiler`. Es la base sobre la que se asienta la gestión de pagos (Change 10), el portal del inquilino (Change 16) y el cuadre de caja del gestor (Change 9, que necesita ver el `precio_mensual` para verificar cobros).

## Goals / Non-Goals

**Goals:** Entidad `ContratoAlquiler` + endpoints CRUD + transiciones automáticas de estado de plaza (`DISPONIBLE ↔ ALQUILADA`) + restricciones de precio por rol.

**Non-Goals:** `PagoAlquiler` (Change 10), recibos PDF (Change 10), portales Angular (Changes 15–18), lógica de morosos (Change 11).

## Decisions

### InquilinoId es obligatorio — la cuenta debe existir antes de crear el contrato

El contrato requiere un `ApplicationUser` activo con rol `INQUILINO`. Esto significa que la invitación (generada al aprobar la solicitud en Change 7) debe haber sido aceptada antes de poder crear el contrato.

**Alternativa descartada:** almacenar `inquilino_email` (nullable userId resolviéndose después). Aumenta complejidad sin beneficio real — el propietario debe coordinar con el inquilino de todas formas para acordar fecha de inicio y precio.

### Un solo contrato ACTIVO por plaza — índice parcial único

Igual que la restricción de `SolicitudAlquiler` en Change 7. Se implementa con índice parcial único en `(plaza_id)` WHERE `estado = 'ACTIVO'` más validación explícita en el endpoint.

### SolicitudId es nullable — el contrato puede crearse sin solicitud previa

El ADMIN o propietario puede formalizar un contrato directamente (inquilino directo, acordado fuera del sistema). La `SolicitudAlquiler` es el camino recomendado pero no obligatorio.

### Transiciones de plaza son side effects del contrato — no se exponen vía PATCH /spots/{id}/estado

`DISPONIBLE → ALQUILADA` ocurre en la misma transacción que la creación del contrato. `ALQUILADA → DISPONIBLE` ocurre en la misma transacción que la finalización/cancelación. El endpoint `PATCH /spots/{id}/estado` rechaza explícitamente estas transiciones con HTTP 422 — el usuario debe actuar sobre el contrato, no sobre la plaza directamente. Esto evita estados inconsistentes (plaza ALQUILADA sin contrato).

### Precio configurable por propietario y por gestor (si plaza delegada)

Consistente con el patrón ya establecido en `SolicitudAlquiler`: el gestor actúa en nombre del propietario cuando `delegada_a_gestor = true`. Sin delegación, el gestor puede leer el precio (para verificar cobros en garita) pero no modificarlo.

### INQUILINO accede a su contrato vía GET /api/v1/contratos/mio

Endpoint dedicado para el inquilino — devuelve el contrato activo propio. Evita exponer IDs de contratos en la URL pública y simplifica el portal del inquilino (Change 16).

## Risks / Trade-offs

- **Contrato creado antes de que el inquilino acepte la invitación**: No es posible — el sistema valida que `InquilinoId` corresponde a un `ApplicationUser` activo. El propietario debe esperar a que el inquilino active su cuenta. Mitigación: en el portal propietario (Change 15) se mostrará si la invitación está pendiente de aceptar.
- **Precio modificado después de emitir recibos**: En MVP no hay recibos históricos hasta Change 10. El precio vigente es siempre el actual del contrato. En el futuro los `PagoAlquiler` guardan el importe cobrado, que es la fuente de verdad histórica.
- **Sin email de notificación al inquilino**: Este change no envía emails. La notificación de "contrato activo" al inquilino se añadirá en Change 16 (portal inquilino) cuando haya portal Angular para enlazar.

## Migration Plan

1. Migración EF Core `AddRentalContracts` — tabla `ContratosAlquiler`.
2. No hay datos existentes que migrar.
3. Rollback: eliminar migración y revertir.

## Open Questions

- ¿Debe el sistema rechazar crear un contrato si la `SolicitudAlquiler` vinculada (`solicitud_id`) tiene un `inquilino_id` diferente al del contrato? Decisión: sí — si se especifica `solicitud_id`, el `inquilino_id` debe coincidir con el email de la solicitud (o al menos pertenecer al mismo parking). Validación explícita en el endpoint.
