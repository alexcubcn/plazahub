## Why

Con Change 7 el ciclo de alquiler llega hasta la aprobación de una `SolicitudAlquiler` y el onboarding del inquilino, pero la relación de alquiler no queda formalizada: no existe entidad que registre precio, fechas ni el inquilino asignado. Sin `ContratoAlquiler` no hay base para la gestión de pagos (Change 10), el portal del inquilino (Change 16) ni el cuadre de caja del gestor (Change 9).

## What Changes

- **Nuevo**: Entidad `ContratoAlquiler` — vincula una `PlazaParking` con un `ApplicationUser` (inquilino) con campos: `plaza_id`, `parking_id`, `inquilino_id` (FK ApplicationUser), `solicitud_id` (FK SolicitudAlquiler, nullable), `fecha_inicio`, `fecha_fin` (nullable, indefinido si null), `precio_mensual`, `estado` (`ACTIVO|FINALIZADO|CANCELADO`), `notas_internas` (opcional).
- **Nuevo**: `POST /api/v1/contratos` — ADMIN, PROPIETARIO (de la plaza) y GESTOR (si `delegada_a_gestor = true`) pueden crear un contrato. Al crearse, la plaza pasa automáticamente a `ALQUILADA`.
- **Nuevo**: `GET /api/v1/contratos` y `GET /api/v1/contratos/{id}` — listado y detalle con filtrado por rol.
- **Nuevo**: `PATCH /api/v1/contratos/{id}` — actualización de precio, fecha de fin y notas (respetando restricciones de rol).
- **Nuevo**: `PATCH /api/v1/contratos/{id}/estado` — finalización o cancelación del contrato. Al pasar a `FINALIZADO` o `CANCELADO`, la plaza vuelve automáticamente a `DISPONIBLE`.
- **Modificado**: Transiciones de estado de `PlazaParking` — `DISPONIBLE → ALQUILADA` y `ALQUILADA → DISPONIBLE` pasan a ser transiciones controladas exclusivamente por el sistema al crear/cerrar contratos.

## Capabilities

### New Capabilities

- `rental-contracts`: Entidad `ContratoAlquiler` y endpoints CRUD. Cubre creación desde solicitud aprobada o directa, consulta por rol, actualización de condiciones y finalización/cancelación con devolución de la plaza a `DISPONIBLE`.

### Modified Capabilities

- `parking-spots`: Añadir transiciones de estado `DISPONIBLE → ALQUILADA` y `ALQUILADA → DISPONIBLE` como transiciones del sistema (no disponibles manualmente vía `PATCH /spots/{id}/estado`).

## Impact

- **Backend — nueva entidad**: `ContratoAlquiler` con migración EF Core.
- **Backend — nuevos endpoints**: `POST /api/v1/contratos`, `GET /api/v1/contratos`, `GET /api/v1/contratos/{id}`, `PATCH /api/v1/contratos/{id}`, `PATCH /api/v1/contratos/{id}/estado`.
- **Backend — efecto secundario en PlazaParking**: al crear un contrato la plaza pasa a `ALQUILADA`; al finalizar/cancelar vuelve a `DISPONIBLE`.
- **Sin cambios en Angular** — los portales que consumen estos endpoints se construyen en los Changes 15–18.
- **Sin lógica de pagos** — `PagoAlquiler` es Change 10. Este change solo establece la entidad contractual base.
