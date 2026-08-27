# Proposal: superadmin-portal

## Why

El SUPER_ADMIN no tiene interfaz Angular propia. Hoy debe operar a través de Swagger para crear parkings, activar módulos premium y gestionar clientes. Sin panel de control global, la plataforma SaaS no puede crecer más allá del parking de seed. Además, el endpoint actual `POST /api/v1/parkings` acepta un `AdminId` (usuario ya existente) que es imposible de rellenar al crear un parking desde cero — el admin del nuevo parking no existe todavía.

## What Changes

- **Portal Angular `/superadmin/*`**: shell con sidenav, con las secciones:
  - **Dashboard**: KPIs globales — total parkings, parkings activos, módulos activados por parking.
  - **Parkings**: listado completo con estado de admin (invitación pendiente / activo), plan y módulos. Acción para crear nuevo parking.
  - **Crear parking**: formulario en un solo paso — slug, adminEmail, plan, dominio custom (opcional). Al guardar: crea el parking con `AdminId = null` y envía automáticamente una `InvitacionRegistro` con `rolDestino = ADMIN` al email indicado.
  - **Módulos premium**: por cada parking, activar/desactivar FLEX, BARRERAS, REPORTING_AVANZADO con toggle.

- **Backend — cambio `AdminId → AdminEmail` en creación de parking**:
  - `POST /api/v1/parkings` acepta `adminEmail` en lugar de `adminId`
  - Al crear: parking con `AdminId = null`, se crea `InvitacionRegistro` (rol ADMIN, parkingId) y se envía email de bienvenida vía SendGrid
  - `GET /api/v1/parkings` incluye campo `adminEmail` y `adminInvitacionPendiente: bool` en la respuesta

- **Seed**: usuario `superadmin@parkinghub.com` ya existe. No se añaden nuevos usuarios de seed.

## Capabilities

### New Capabilities
- `superadmin-portal`: Portal Angular `/superadmin/*` para el SUPER_ADMIN — listado y creación de parkings, gestión de módulos premium, KPIs globales de plataforma.

### Modified Capabilities
- `parking-tenancy`: Cambia el contrato de creación de parking (`AdminId` → `AdminEmail` con auto-invitación). La respuesta de `GET /api/v1/parkings` incluye estado de la invitación del admin.

## Impact

- **Backend**: `ParkingsController.CreateParking` — nuevo request body (`adminEmail`), lógica de invitación automática. `ParkingResponse` — nuevos campos `adminEmail`, `adminInvitacionPendiente`.
- **Frontend**: nuevo módulo Angular `/superadmin/*` con shell, rutas, servicio y 3 secciones (parkings, crear parking, módulos).
- **Seed**: `DatabaseSeeder` — el parking "barcelona" se crea con `AdminId` ya asignado (flujo especial de seed, no pasa por la invitación); sin cambios en seed.
- **Emails**: envío real via SendGrid al crear parking (ya funciona en otros flows de invitación).
- **No hay migración de EF Core**: `AdminId` ya es nullable en `Parking`; solo cambia la lógica de creación.
