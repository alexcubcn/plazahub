# Proposal: manager-interface

## Why

El gestor de garita tiene acceso a endpoints de turno, pagos y plazas delegadas, pero no tiene ningún portal Angular para operar. Sin interfaz, no puede abrir/cerrar turnos, registrar cobros ni gestionar solicitudes de alquiler de las plazas que tiene asignadas. Es el portal operativo más crítico para el día a día del parking.

## What Changes

- **Portal Angular `/gestor/*`**: shell con sidenav responsive (igual que propietario/inquilino), con las secciones:
  - **Dashboard**: estado del turno activo, pagos pendientes del día, plazas delegadas activas.
  - **Turno**: abrir turno (si no hay activo), ver turno activo con temporizador, cerrar turno con formulario de cuadre de caja (efectivo cobrado, entregado a propietarios, saldo en caja).
  - **Historial de turnos**: lista de turnos cerrados con resúmenes.
  - **Plazas delegadas**: lista de plazas asignadas al gestor (`delegada_a_gestor = true`), con estado y contrato activo si existe.
  - **Cobros en garita**: lista de pagos pendientes de plazas delegadas; registrar pago en efectivo (`EN_GARITA`), confirmar Bizum, ver detalle y descargar recibo PDF.
  - **Solicitudes de alquiler**: lista de solicitudes pendientes de plazas delegadas; aprobar o rechazar con motivo.
  - **Incidencias**: crear incidencia (tipo, urgencia, descripción), ver incidencias abiertas del parking.
  - **Comunicados**: lectura de comunicados y circulares del parking.
- **Sección placeholder Flex**: si el módulo FLEX está activo, mostrar entrada en el menú reservada para la futura sección de sesiones flex (sin implementación real).
- **Rutas lazy-loaded** en `gestor.routes.ts` (actualmente vacío).
- **Servicios Angular** que consumen los endpoints existentes (sin nuevos endpoints de backend).

## Capabilities

### New Capabilities

- `manager-portal`: Portal Angular completo para el rol GESTOR — turno activo, cuadre de caja, cobros en garita, plazas delegadas, solicitudes de alquiler, incidencias y comunicados.

### Modified Capabilities

_(ninguna — todos los endpoints de backend ya existen; solo se añade la capa de UI)_

## Impact

- **Angular**: `plazahub-web/src/app/gestor/` — reescritura de `gestor-shell.ts`, `gestor.routes.ts` y creación de todos los componentes de sección.
- **Backend**: sin cambios. Endpoints existentes utilizados:
  - `GET/POST /api/v1/turnos`, `PATCH /api/v1/turnos/{id}/cierre`
  - `GET/POST /api/v1/pagos`, `PATCH /api/v1/pagos/{id}/estado`, `GET /api/v1/pagos/{id}/recibo`
  - `GET /api/v1/spots` (plazas delegadas)
  - `GET/PATCH /api/v1/solicitudes-alquiler`
  - `GET/POST /api/v1/incidencias`
  - `GET /api/v1/comunicados`
- **Auth**: `AuthGuard` con rol `GESTOR` (ya implementado en `app.routes.ts`).
- **Sin nuevas migraciones ni cambios de dominio**.
