# Notas para change #19: superadmin-portal

## Flujo de creación del primer ADMIN de un parking

### Problema actual
`POST /api/v1/parkings` acepta `AdminId` (ID de usuario existente), pero el admin del parking
no existe todavía como usuario cuando se crea el parking. Actualmente se pone el ID del
SUPER_ADMIN como placeholder.

### Mejora propuesta
Cambiar `CreateParkingRequest` para aceptar `AdminEmail` en lugar de `AdminId`.
Al crear el parking, el sistema debe:
1. Crear el parking con `AdminId = null` (o el SUPER_ADMIN como temporal)
2. Crear automáticamente una `InvitacionRegistro` con `rolDestino = ADMIN` para ese email
3. Enviar el email de invitación vía SendGrid
4. Cuando el admin acepta la invitación, actualizar `parking.AdminId` con el nuevo usuario

### Flujo completo desde el panel SUPER_ADMIN
El panel debe permitir en un solo formulario:
- Nombre / slug del parking
- Email del administrador
- Plan (ESTANDAR, PREMIUM, etc.)
- Dominio custom (opcional)

Al guardar → parking creado + invitación enviada automáticamente.

### Gestión de invitaciones pendientes
El panel debe mostrar qué parkings tienen el admin en estado "invitación pendiente"
(aún no ha aceptado) vs "activo".

### Referencia de implementación
- Entidad: `src/ParkingHub.Domain/Invitations/InvitacionRegistro.cs`
- Endpoints existentes: `InvitationsController.cs`
  - `POST /api/v1/invitations` — crear invitación (ya funciona)
  - `GET /api/v1/invitations/validate/{token}` — validar token
  - `POST /api/v1/invitations/accept` — aceptar y crear cuenta
- Spec: `openspec/specs/invitation-system/spec.md`
