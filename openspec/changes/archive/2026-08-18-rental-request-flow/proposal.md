## Why

El catálogo público muestra plazas disponibles para alquilar pero no existe ningún mecanismo para que un visitante exprese interés de alquiler ni para que el propietario (o gestor delegado) lo apruebe e inicie el proceso de onboarding del inquilino. Sin este change, el ciclo de alquiler no puede arrancar.

## What Changes

- **Nuevo**: Entidad `SolicitudAlquiler` — solicitud pública de alquiler vinculada a una `PlazaParking` en estado `DISPONIBLE`. Campos: `plaza_id`, `nombre`, `email`, `telefono`, `mensaje` (opcional), `estado` (`PENDIENTE|APROBADA|RECHAZADA|CANCELADA`).
- **Nuevo**: Endpoint público `POST /api/v1/spots/{id}/solicitudes-alquiler` (AllowAnonymous) — visitante envía solicitud sin necesidad de cuenta.
- **Nuevo**: Endpoints autenticados para listar y gestionar solicitudes (`ADMIN`, `PROPIETARIO`, `GESTOR` si plaza delegada).
- **Nuevo**: Email de notificación al propietario (o al gestor, si la plaza tiene `delegada_a_gestor = true`) cuando llega una solicitud nueva.
- **Nuevo**: Flujo de aprobación — al aprobar una solicitud, el sistema verifica si el email del solicitante tiene `ApplicationUser` activo:
  - Si no tiene cuenta: crea `InvitacionRegistro` con rol `INQUILINO` y envía email con enlace de activación.
  - Si tiene cuenta: omite la invitación y el solicitante puede acceder directamente.
- **Nuevo**: Email de confirmación al solicitante al aprobar su solicitud (con enlace de invitación si procede).
- **Nuevo**: Rechazo de solicitud con email de notificación al solicitante.
- **Sin cambio de estado de plaza** — la plaza permanece `DISPONIBLE` hasta que se formalice el `ContratoAlquiler` en el Change 8.

## Capabilities

### New Capabilities

- `rental-requests`: Gestión del ciclo de vida de `SolicitudAlquiler`. Cubre el formulario público de solicitud, notificación al propietario/gestor, y el flujo de aprobación/rechazo con onboarding del inquilino vía invitación.

### Modified Capabilities

- `invitation-system`: Añadir escenario de `InvitacionRegistro` con rol `INQUILINO` creada desde el flujo de aprobación de alquiler (hasta ahora solo se usaba para `PROPIETARIO`).

## Impact

- **Backend — nueva entidad**: `SolicitudAlquiler` con migración EF Core.
- **Backend — nuevos endpoints**: `POST /api/v1/spots/{id}/solicitudes-alquiler` (público), `GET/PATCH` para gestión (ADMIN, PROPIETARIO, GESTOR delegado).
- **Email**: dos plantillas SendGrid nuevas — notificación al propietario/gestor al recibir solicitud, y confirmación al solicitante al aprobar/rechazar.
- **Sin cambios en Angular** — los portales de propietario, gestor y administración que consumen estos endpoints se construyen en los Changes 15–18. La página de detalle de plaza alquiler ya tiene un CTA de contacto que apuntará a este endpoint.
- **Sin cambios de estado de plaza** — esa responsabilidad recae en el Change 8 (`rental-contracts`).
