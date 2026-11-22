## MODIFIED Requirements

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
