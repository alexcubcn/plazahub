# Capability: gestor-shifts

## Purpose

Defines the operational shift management for the GESTOR role: opening/closing shifts, cash reconciliation at closure, and querying shift history. Each shift tracks who opened it, when, and the cash figures at close. One active shift per parking at a time is enforced.

## Requirements

### Requirement: Apertura de turno por el gestor
El GESTOR o VIGILANTE SHALL poder abrir un turno mediante `POST /api/v1/turnos` (`[Authorize(Roles = "GESTOR,VIGILANTE,ADMIN,SUPER_ADMIN")]`). Solo puede existir un `Turno` en estado `ACTIVO` por parking al mismo tiempo; intentar abrir un segundo turno con otro ya `ACTIVO` SHALL devolver HTTP 422. El turno queda con `Estado = ACTIVO`, `FechaInicio = UTC now`, `GestorId` del usuario autenticado y `TipoTurno = GESTION` (si el creador es GESTOR o ADMIN) o `TipoTurno = VIGILANCIA` (si el creador es VIGILANTE).

#### Scenario: Apertura exitosa del primer turno del día por GESTOR
- **WHEN** un GESTOR llama a `POST /api/v1/turnos` y no existe ningún `Turno` ACTIVO en el parking
- **THEN** el sistema SHALL crear el turno con `Estado = ACTIVO`, `TipoTurno = GESTION` y devolver HTTP 201

#### Scenario: Apertura exitosa por VIGILANTE
- **WHEN** un VIGILANTE llama a `POST /api/v1/turnos` y no existe ningún `Turno` ACTIVO en el parking
- **THEN** el sistema SHALL crear el turno con `Estado = ACTIVO`, `TipoTurno = VIGILANCIA` y devolver HTTP 201

#### Scenario: Intento de apertura con turno ya activo
- **WHEN** cualquier usuario llama a `POST /api/v1/turnos` y ya existe un `Turno` con estado `ACTIVO` en el parking
- **THEN** el sistema SHALL devolver HTTP 422 con mensaje indicando que ya hay un turno activo

#### Scenario: ADMIN puede abrir turno en nombre del parking
- **WHEN** un ADMIN autenticado llama a `POST /api/v1/turnos`
- **THEN** el sistema SHALL crear el turno correctamente con el userId del ADMIN como GestorId y `TipoTurno = GESTION`

### Requirement: Consulta del turno activo
`GET /api/v1/turnos/activo` (`[Authorize(Roles = "GESTOR,ADMIN,SUPER_ADMIN")]`) SHALL devolver el turno con estado `ACTIVO` del parking resuelto por el tenant. Si no hay turno activo, SHALL devolver HTTP 404.

#### Scenario: Turno activo encontrado
- **WHEN** existe un `Turno` ACTIVO en el parking y el GESTOR llama a `GET /api/v1/turnos/activo`
- **THEN** el sistema SHALL devolver HTTP 200 con los datos del turno activo

#### Scenario: Sin turno activo
- **WHEN** no existe ningún `Turno` ACTIVO en el parking
- **THEN** `GET /api/v1/turnos/activo` SHALL devolver HTTP 404

#### Scenario: Gestor ve pagos EN_GARITA durante turno activo
- **WHEN** un GESTOR con un turno `ACTIVO` consulta `GET /api/v1/pagos?estado=EN_GARITA`
- **THEN** el sistema SHALL devolver los pagos EFECTIVO en estado `EN_GARITA` del parking, permitiendo al gestor saber qué efectivo tiene pendiente de entregar a propietarios en ese turno

### Requirement: Listado e historial de turnos
`GET /api/v1/turnos` (`[Authorize]`) SHALL devolver los turnos del parking paginados, ordenados por `FechaInicio` DESC. ADMIN/SUPER_ADMIN ven todos los turnos. GESTOR solo ve sus propios turnos (filtro por `GestorId`). Parámetros opcionales: `estado` (ACTIVO|CERRADO), `gestorId`, `desde` (DateTime), `hasta` (DateTime).

#### Scenario: ADMIN lista todos los turnos
- **WHEN** un ADMIN llama a `GET /api/v1/turnos`
- **THEN** el sistema SHALL devolver todos los turnos del parking (ACTIVOS y CERRADOS) ordenados por FechaInicio DESC

#### Scenario: GESTOR solo ve sus propios turnos
- **WHEN** un GESTOR llama a `GET /api/v1/turnos`
- **THEN** el sistema SHALL devolver únicamente los turnos cuyo `GestorId` coincide con el userId del GESTOR autenticado

#### Scenario: Filtro por estado
- **WHEN** se llama a `GET /api/v1/turnos?estado=CERRADO`
- **THEN** el sistema SHALL devolver únicamente los turnos con `Estado = CERRADO`

### Requirement: Detalle de un turno
`GET /api/v1/turnos/{id}` (`[Authorize]`) SHALL devolver el detalle del turno si pertenece al parking del tenant. GESTOR solo puede ver sus propios turnos; ADMIN/SUPER_ADMIN pueden ver cualquiera. HTTP 404 si no existe o no tiene acceso.

#### Scenario: Gestor consulta su propio turno
- **WHEN** un GESTOR llama a `GET /api/v1/turnos/{id}` con el Id de un turno propio
- **THEN** el sistema SHALL devolver HTTP 200 con el detalle completo del turno

#### Scenario: Gestor intenta ver turno de otro gestor
- **WHEN** un GESTOR llama a `GET /api/v1/turnos/{id}` con el Id de un turno de otro usuario
- **THEN** el sistema SHALL devolver HTTP 404

### Requirement: Cierre de turno con cuadre de caja
`PATCH /api/v1/turnos/{id}/cierre` (`[Authorize(Roles = "GESTOR,VIGILANTE,ADMIN,SUPER_ADMIN")]`) SHALL cerrar el turno. Cuando el cierre lo realiza GESTOR o ADMIN, se requieren los datos del cuadre de caja: `EfectivoCobrado` (decimal, requerido), `EfectivoEntregadoPropietarios` (decimal, requerido), `NotasCierre` (string?, maxlength 1000). El sistema SHALL calcular y persistir `EfectivoEnCajaCierre = EfectivoCobrado - EfectivoEntregadoPropietarios`. Cuando el cierre lo realiza VIGILANTE, los campos financieros son ignorados (persisten a cero). Solo se puede cerrar un turno en estado `ACTIVO`. GESTOR y VIGILANTE solo pueden cerrar su propio turno; ADMIN/SUPER_ADMIN pueden cerrar cualquiera. Al cerrar: `Estado = CERRADO`, `FechaFin = UTC now`.

#### Scenario: Cierre exitoso por GESTOR con cuadre de caja
- **WHEN** el GESTOR llama a `PATCH /api/v1/turnos/{id}/cierre` con `EfectivoCobrado = 350.00` y `EfectivoEntregadoPropietarios = 200.00`
- **THEN** el sistema SHALL actualizar el turno a `Estado = CERRADO`, `FechaFin = UTC now`, `EfectivoEnCajaCierre = 150.00` y devolver HTTP 200

#### Scenario: Cierre por VIGILANTE sin cuadre de caja
- **WHEN** el VIGILANTE llama a `PATCH /api/v1/turnos/{id}/cierre` con `NotasCierre = "Sin incidencias"` (sin campos financieros)
- **THEN** el sistema SHALL cerrar el turno con `EfectivoCobrado = 0`, `EfectivoEnCajaCierre = 0` y devolver HTTP 200

#### Scenario: Intento de cerrar turno ya cerrado
- **WHEN** se llama a `PATCH /api/v1/turnos/{id}/cierre` sobre un turno con `Estado = CERRADO`
- **THEN** el sistema SHALL devolver HTTP 422 con mensaje indicando que el turno ya está cerrado

#### Scenario: Gestor intenta cerrar turno de otro gestor
- **WHEN** un GESTOR llama a `PATCH /api/v1/turnos/{id}/cierre` con el Id de un turno que no le pertenece
- **THEN** el sistema SHALL devolver HTTP 403

### Requirement: Panel del turno muestra visitas programadas para hoy
El sistema SHALL incluir en la respuesta de `GET /api/v1/turnos/activo` (o como endpoint separado `GET /api/v1/turnos/activo/visitas-hoy`) la lista de `VisitaGarita` con estado PROGRAMADA cuya fecha coincide con la fecha actual del parking, para que el Gestor sepa quién planea pasar ese día.

#### Scenario: Gestor abre turno y ve visitas programadas para hoy
- **WHEN** un GESTOR llama a `GET /api/v1/garita/visitas?fecha={hoy}` durante un turno activo
- **THEN** el sistema SHALL devolver todas las `VisitaGarita` en estado PROGRAMADA para la fecha de hoy, con el nombre del inquilino y la franja horaria

#### Scenario: Sin visitas programadas para hoy
- **WHEN** un GESTOR consulta las visitas de hoy y no hay ninguna `VisitaGarita` PROGRAMADA para la fecha actual
- **THEN** el sistema SHALL devolver un array vacío (no un error)

### Requirement: Panel de turno muestra recordatorio de disponibilidad no configurada
El sistema SHALL incluir en la respuesta de `GET /api/v1/turnos/activo` un flag `sin_disponibilidad_proximos_7_dias` cuando no existen `DiaGarita` futuros en los próximos 7 días para el parking, para alertar al Gestor de que el calendario no está actualizado.

#### Scenario: Gestor con calendario vacío en los próximos 7 días
- **WHEN** no hay ningún `DiaGarita` con fecha en los próximos 7 días para el parking
- **THEN** la respuesta de `GET /api/v1/turnos/activo` SHALL incluir `"sin_disponibilidad_proximos_7_dias": true`

#### Scenario: Gestor con al menos un día configurado
- **WHEN** existe al menos un `DiaGarita` con fecha en los próximos 7 días
- **THEN** la respuesta SHALL incluir `"sin_disponibilidad_proximos_7_dias": false`
