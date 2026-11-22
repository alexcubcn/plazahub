## ADDED Requirements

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
