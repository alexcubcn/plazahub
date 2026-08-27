# Design: superadmin-portal

## Context

El change implementa el portal Angular `/superadmin/*` y cambia el contrato de creación de parking (`AdminId → AdminEmail`). El sistema de invitaciones (`InvitacionRegistro`, `POST /api/v1/invitations`, `POST /api/v1/invitations/accept`) ya existe y funciona para propietarios e inquilinos — se reutiliza para el flujo de ADMIN. `ParkingResponse` actualmente incluye `AdminId` directamente; hay que enriquecer la respuesta sin romper las rutas existentes del frontend.

## Goals / Non-Goals

**Goals:**
- Portal Angular completo para SUPER_ADMIN en `/superadmin/*`
- Cambio `AdminId → AdminEmail` en `POST /api/v1/parkings` con auto-invitación
- `GET /api/v1/parkings` enriquecido con `adminEmail` + `adminInvitacionPendiente`
- Cuando el admin acepta la invitación, `parking.AdminId` se actualiza automáticamente

**Non-Goals:**
- CRUD completo de parking (editar slug, borrar parking) — fuera de MVP
- Gestión de planes (upgrade/downgrade) — fuera de MVP
- Métricas financieras globales en dashboard — solo KPIs de recuento

## Decisions

### D1: Reutilizar el sistema de invitaciones existente
`InvitacionRegistro` ya tiene `ParkingId` y `RolDestino`. Se crea con rol `ADMIN` y el `parkingId` recién creado. El flujo `accept` existente en `InvitationsController` ya asigna `ParkingId` al usuario — solo hay que añadir la actualización de `parking.AdminId` cuando el rol es `ADMIN`.

**Alternativa descartada:** campo `AdminEmail` directo en `Parking`. Requeriría migración y duplicaría datos ya presentes en la invitación.

### D2: `adminEmail` en `ParkingResponse` se obtiene de la invitación activa
Para no añadir columna a `Parkings`, `GET /api/v1/parkings` hace un join con `InvitacionesRegistro` para obtener el email del admin cuando `AdminId = null`. Si `AdminId != null`, se busca en `AspNetUsers`.

**Trade-off:** query ligeramente más compleja. Aceptable dado el volumen de parkings esperado en MVP (decenas, no miles).

### D3: Portal Angular — patrón idéntico a admin-portal y gestor
Shell con `MatSidenav` + `BreakpointObserver`, rutas lazy-loaded, `SuperAdminService` con métodos de API. No hay contexto de parking (el SUPER_ADMIN no pertenece a ningún parking). Las llamadas a módulos usan el `parkingId` del listado, no del contexto de tenant.

### D4: Módulos — toggles inline en el listado de parkings
Los módulos se gestionan directamente desde la tarjeta de cada parking con `MatSlideToggle`. No hay vista separada de módulos por parking — simplifica el flujo SUPER_ADMIN al mínimo viable.

### D5: Guard de ruta Angular — `RoleGuard` existente
Reutilizar el `RoleGuard` (o `AuthGuard` con `requiredRole`) ya implementado en otros portales. La ruta `/superadmin` tendrá `canActivate: [roleGuard]` con `data: { role: 'SUPER_ADMIN' }`.

## Risks / Trade-offs

- **[Riesgo] `POST /api/v1/parkings` es un breaking change**: el body cambia de `adminId: string` a `adminEmail: string`. Solo lo usa el SUPER_ADMIN (actualmente vía Swagger) — impacto cero en producción, pero el seed de `DatabaseSeeder` ya usa la entidad directamente (no el endpoint), así que el seed no se ve afectado.
  - **Mitigación**: verificar que ningún test de integración usa el endpoint de creación con `adminId`.

- **[Riesgo] Invitación de admin puede expirar antes de ser aceptada**: si el token caduca, el parking queda sin admin.
  - **Mitigación**: el SUPER_ADMIN puede reenviar la invitación desde el panel (acción "Reenviar invitación" en el listado, llama a `POST /api/v1/invitations` de nuevo).

## Migration Plan

1. Modificar `ParkingResponse` — añadir `adminEmail: string?`, `adminInvitacionPendiente: bool`
2. Modificar `CreateParkingRequest` — reemplazar `adminId` por `adminEmail`  
3. Modificar `ParkingsController.CreateParking` — lógica de invitación automática
4. Modificar `ParkingsController.GetParkings` — query enriquecida
5. Modificar `InvitationsController.AcceptInvitation` — actualizar `parking.AdminId` cuando `rolDestino = ADMIN`
6. Angular: `SuperAdminService`, shell, rutas, componentes Dashboard y Parkings
7. `AuthGuard` / `RoleGuard` — asegurar que `/superadmin/*` requiere `SUPER_ADMIN`
8. Seed — no cambia (crea entidad directamente)
