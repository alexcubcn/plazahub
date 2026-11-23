# Spec: vigilante-shifts

## Purpose

Extensión del módulo de turnos para soportar el rol VIGILANTE. Define el campo TipoTurno (GESTION/VIGILANCIA), los permisos de apertura y cierre de turno para VIGILANTE, y la exclusión de turnos de vigilancia de los cálculos financieros.

## Requirements

### Requirement: Campo TipoTurno en la entidad Turno
La entidad `Turno` SHALL incluir un campo `TipoTurno: string` con valores posibles `GESTION` (default) y `VIGILANCIA`. Los turnos creados por roles GESTOR o ADMIN tendrán `TipoTurno = GESTION`. Los turnos creados por VIGILANTE tendrán `TipoTurno = VIGILANCIA`. Este campo SHALL incluirse en la migración EF Core y en los DTOs de respuesta de turno.

#### Scenario: Turno de GESTOR tiene TipoTurno GESTION
- **WHEN** un GESTOR abre un turno con `POST /api/v1/turnos`
- **THEN** el turno creado SHALL tener `TipoTurno = GESTION`

#### Scenario: Turno de VIGILANTE tiene TipoTurno VIGILANCIA
- **WHEN** un VIGILANTE abre un turno con `POST /api/v1/turnos`
- **THEN** el turno creado SHALL tener `TipoTurno = VIGILANCIA`

### Requirement: VIGILANTE puede abrir turno de vigilancia
El endpoint `POST /api/v1/turnos` SHALL aceptar el rol `VIGILANTE` además de `GESTOR`, `ADMIN` y `SUPER_ADMIN`. El turno se crea con `TipoTurno = VIGILANCIA` cuando el creador es VIGILANTE. La restricción de un solo turno ACTIVO por parking SHALL aplicarse igual: no puede coexistir un turno GESTION y un turno VIGILANCIA simultáneamente en el mismo parking.

#### Scenario: VIGILANTE abre turno en parking sin turno activo
- **WHEN** un VIGILANTE llama a `POST /api/v1/turnos` y no existe turno ACTIVO en el parking
- **THEN** el sistema SHALL crear el turno con `TipoTurno = VIGILANCIA`, `Estado = ACTIVO` y devolver HTTP 201

#### Scenario: VIGILANTE no puede abrir turno si ya hay uno activo
- **WHEN** un VIGILANTE llama a `POST /api/v1/turnos` y ya existe un turno ACTIVO (de cualquier tipo)
- **THEN** el sistema SHALL devolver HTTP 422

### Requirement: VIGILANTE puede cerrar su turno sin cuadre de caja
El endpoint `PATCH /api/v1/turnos/{id}/cierre` SHALL aceptar el rol `VIGILANTE`. Cuando el cierre lo realiza un VIGILANTE, los campos `EfectivoCobrado`, `EfectivoEntregadoPropietarios` y `EfectivoEnCajaCierre` SHALL ser ignorados (persisten como `0` o `null`). Solo se requiere la nota de cierre (opcional). El VIGILANTE solo puede cerrar su propio turno.

#### Scenario: VIGILANTE cierra su turno con nota
- **WHEN** un VIGILANTE llama a `PATCH /api/v1/turnos/{id}/cierre` con `NotasCierre = "Ronda completada sin incidencias graves"`
- **THEN** el sistema SHALL cerrar el turno con `Estado = CERRADO`, `FechaFin = UTC now`, `EfectivoCobrado = 0`, `EfectivoEnCajaCierre = 0` y devolver HTTP 200

#### Scenario: VIGILANTE no puede cerrar turno de otro usuario
- **WHEN** un VIGILANTE llama a `PATCH /api/v1/turnos/{id}/cierre` con el Id de un turno de otro usuario
- **THEN** el sistema SHALL devolver HTTP 403

### Requirement: KPIs financieros excluyen turnos VIGILANCIA
Los endpoints de reporting y dashboard que calculan totales de efectivo cobrado, cuadre de caja o resumen de turnos SHALL filtrar por `TipoTurno = GESTION` para excluir los turnos de vigilancia de los cálculos financieros.

#### Scenario: Dashboard financiero excluye turno VIGILANCIA
- **WHEN** el ADMIN consulta el resumen financiero de turnos
- **THEN** los turnos con `TipoTurno = VIGILANCIA` SHALL ser excluidos de los totales de efectivo
