# Proposal: admin-portal

## Why

El administrador del parking (rol ADMIN) carece de interfaz Angular propia. Hoy solo puede operar a través de Swagger o de los portales de otros roles. Sin panel de administración, no puede gestionar plazas, invitar propietarios y gestores, ver el estado de contratos y pagos, crear comunicados ni configurar los turnos del parking. Es el portal de control del día a día del parking.

## What Changes

- **Portal Angular `/admin/*`**: shell con sidenav responsive (mismo patrón que propietario/gestor), con las secciones:
  - **Dashboard**: resumen operativo: plazas ocupadas/disponibles, contratos activos, pagos pendientes del mes, morosos, turno activo (si existe), solicitudes de alquiler pendientes.
  - **Plazas**: listado completo de plazas del parking con estado, propietario, delegación al gestor y contrato activo. Acciones: cambiar estado, habilitar/deshabilitar delegación al gestor, acceder al detalle de cada plaza.
  - **Propietarios**: listado de propietarios del parking; invitar nuevo propietario (crea `PropietarioProfile` + invitación de registro); ver detalle; dar de baja.
  - **Contratos**: listado de contratos activos e histórico; crear contrato directamente (plaza + inquilino ya registrado); cambiar estado (ACTIVO → FINALIZADO); configurar método de pago.
  - **Pagos**: listado de pagos de alquiler con filtros (estado, plaza, periodo); confirmar o actualizar estados; morosos de comunidad.
  - **Solicitudes de alquiler**: pendientes para plazas no delegadas al gestor; aprobar o rechazar.
  - **Usuarios**: listar todos los usuarios del parking (propietarios, gestores, inquilinos); invitar nuevo gestor; ver roles asignados.
  - **Turnos**: historial de turnos cerrados; configuración de turnos (`ConfiguracionTurnos`: número de turnos, horarios).
  - **Comunicados**: crear comunicado/circular; listar comunicados publicados.
  - **Incidencias**: listar incidencias del parking con filtros de estado y urgencia; cambiar estado; asignar.
  - **Configuración del parking**: datos del parking actual (nombre, slug, plan); módulos premium activos (read-only — solo SUPER_ADMIN activa).

## Capabilities

### New Capabilities

- `admin-portal`: Portal Angular completo para el rol ADMIN — gestión de plazas, propietarios, contratos, pagos, solicitudes, usuarios, turnos, comunicados, incidencias y configuración del parking.

### Modified Capabilities

_(ninguna — todos los endpoints de backend ya existen; solo se añade la capa de UI)_

## Impact

- **Angular**: `plazahub-web/src/app/admin/` — reescritura de `admin-shell.ts` (actualmente vacío), `admin.routes.ts` y creación de todos los componentes de sección.
- **Backend**: sin cambios. Endpoints existentes utilizados:
  - `GET /api/v1/parkings/current` — datos del parking actual y módulos activos
  - `GET /api/v1/spots`, `PATCH /api/v1/spots/{id}/estado`, `PATCH /api/v1/spots/{id}/delegacion`, `PUT /api/v1/spots/{id}/caracteristicas`
  - `GET/POST /api/v1/propietarios`, `DELETE /api/v1/propietarios/{id}`
  - `GET/POST /api/v1/contratos`, `PATCH /api/v1/contratos/{id}`, `PATCH /api/v1/contratos/{id}/estado`, `PATCH /api/v1/contratos/{id}/metodo-pago`
  - `GET /api/v1/pagos`, `PATCH /api/v1/pagos/{id}/estado`
  - `GET /api/v1/solicitudes-alquiler`, `PATCH /api/v1/solicitudes-alquiler/{id}/estado`
  - `POST /api/v1/invitations` — invitar gestores y propietarios
  - `GET/POST /api/v1/turnos`, `GET/PUT /api/v1/parkings/{id}/configuracion-turnos`
  - `GET/POST /api/v1/comunicados`
  - `GET /api/v1/incidencias`, `PATCH /api/v1/incidencias/{id}/estado`
- **Auth**: `AuthGuard` + `RoleGuard` con rol `ADMIN` (ya implementado en `app.routes.ts`).
- **Sin nuevas migraciones ni cambios de dominio**.
