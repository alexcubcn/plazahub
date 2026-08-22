## Context

Con Change 4 y 6 las plazas tienen estados, propietarios y delegación al gestor. El catálogo Angular ya expone plazas `DISPONIBLE`. Falta el mecanismo para que un visitante solicite alquilar y el propietario/gestor lo apruebe iniciando el onboarding del inquilino.

La entidad `InvitacionRegistro` ya existe (Change 2) y soporta cualquier rol (`INQUILINO` está en el enum `rol_destino`). La lógica de envío de email vía `IEmailService` (SendGrid) ya está operativa.

## Goals / Non-Goals

**Goals**: Entidad `SolicitudAlquiler` + endpoints CRUD + flujo de aprobación con creación automática de `InvitacionRegistro INQUILINO` + 2 plantillas de email (notificación al propietario/gestor, confirmación al solicitante).

**Non-Goals**: ContratoAlquiler (Change 8), portal Angular de gestión de solicitudes (Changes 15–18), lógica de pagos (Change 10).

## Decisions

### SolicitudAlquiler como entidad independiente (no agregado de PlazaParking)

`SolicitudAlquiler` es una entidad propia con FK a `PlazaParking`, no un value object embebido. Razones: N solicitudes por plaza simultáneas, ciclo de vida propio (estados independientes de la plaza), y necesidad de consulta directa por rol (GESTOR lista sus solicitudes sin pasar por la plaza).

### Aprobación: máximo una APROBADA por plaza

El sistema rechaza aprobar si ya existe otra `SolicitudAlquiler` en estado `APROBADA` para la misma plaza. Esto evita crear dos `InvitacionRegistro` para la misma plaza antes de que el contrato se formalice. La restricción se implementa como índice parcial único en `(plaza_id, estado)` WHERE `estado = 'APROBADA'` más validación explícita en el endpoint.

### Destinatario de la notificación: propietario vs. gestor

La lógica de routing del email sigue el mismo patrón que `ContactoInteresCompra` (Change 5):
- `delegada_a_gestor = false` → email al `PropietarioProfile.Email`
- `delegada_a_gestor = true` → email al `ApplicationUser` con rol `GESTOR` del parking

Si la plaza no tiene `PropietarioProfile`, el fallback es el email del ADMIN del parking (`Parking.AdminId`).

### Reutilización de InvitacionRegistro sin nueva entidad

No se crea una entidad `InvitacionInquilino` separada. Se reutiliza `InvitacionRegistro` con `rol_destino = INQUILINO`. La vinculación futura `SolicitudAlquiler → InvitacionRegistro → ApplicationUser → ContratoAlquiler` se resuelve en Change 8 buscando el usuario por email.

`SolicitudAlquiler` guarda opcionalmente `invitacion_id` (nullable FK) para trazabilidad directa si se creó invitación.

### Emails: builder simple sin plantilla HTML compleja

Igual que `ContactoInteresEmailBuilder` del Change 5: clases estáticas `SolicitudAlquilerEmailBuilder` y `AprobacionSolicitudEmailBuilder` que construyen `EmailMessage` con cuerpo en texto plano / HTML básico. Sin motor de plantillas externo en MVP.

## Risks / Trade-offs

- **Solicitudes duplicadas del mismo email**: un visitante puede enviar N solicitudes para la misma plaza. Mitigación: el endpoint devuelve 201 siempre (no exponer si el email ya solicitó — privacidad). El propietario ve todas en el panel y gestiona manualmente.
- **Plaza sin propietario asignado**: el fallback al ADMIN puede perderse si el ADMIN no revisa ese email. Mitigación: documentar en onboarding de ADMIN; no es un caso frecuente.
- **Email de gestor**: se busca el `ApplicationUser` con rol `GESTOR` del parking. Si hay múltiples gestores (futuro), solo se notifica al primero activo. Aceptable en MVP con 1 gestor por parking.

## Migration Plan

1. Crear migración EF Core `AddRentalRequests` — nueva tabla `SolicitudesAlquiler` + columna `invitacion_id` nullable.
2. No hay datos existentes que migrar.
3. Rollback: eliminar la migración y revertir.

## Open Questions

- ¿El solicitante puede cancelar su propia solicitud desde el portal público (sin cuenta)? Por ahora no: sin autenticación no hay forma de verificar identidad. Si en el futuro se implementa, se añadiría un token de cancelación en el email de confirmación (patrón similar a `session_token` de Flex).
