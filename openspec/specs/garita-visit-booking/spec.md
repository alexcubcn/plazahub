# Capability: garita-visit-booking

## Purpose

Gestión de visitas programadas a la garita por parte de Inquilinos: marcar, cancelar y consultar visitas a las franjas disponibles. Los Gestores reciben notificaciones y pueden consultar todas las visitas del parking.

## Requirements

### Requirement: Inquilino puede marcar una visita en una franja disponible
El sistema SHALL permitir a un Inquilino autenticado registrar una `VisitaGarita` en una franja disponible, indicando el día y la franja en que planea pasar a dejar el pago.

#### Scenario: Marcar visita en franja disponible y dentro del límite
- **WHEN** un Inquilino envía POST `/api/v1/garita/visitas` con `franja_garita_id` y una nota opcional
- **THEN** el sistema crea la `VisitaGarita` con estado PROGRAMADA y devuelve 201

#### Scenario: Franja en día fuera del límite de antelación
- **WHEN** un Inquilino intenta marcar una visita en una franja cuya fecha supera `max_dias_antelacion`
- **THEN** el sistema devuelve 422 Unprocessable Entity con mensaje explicativo

#### Scenario: Franja en día ya pasado
- **WHEN** un Inquilino intenta marcar una visita en una franja cuya fecha ya pasó
- **THEN** el sistema devuelve 422 Unprocessable Entity

#### Scenario: Múltiples inquilinos en la misma franja
- **WHEN** un segundo Inquilino marca visita en una franja donde otro ya está registrado
- **THEN** el sistema acepta la solicitud; no hay límite de aforo por franja

#### Scenario: Inquilino ya tiene visita en esa franja
- **WHEN** un Inquilino intenta marcar visita en una franja en la que ya tiene una `VisitaGarita` activa
- **THEN** el sistema devuelve 409 Conflict

### Requirement: Notificación al Gestor cuando Inquilino marca visita
El sistema SHALL enviar un email a todos los Gestores del parking cuando un Inquilino registra una `VisitaGarita`.

#### Scenario: Inquilino marca visita
- **WHEN** se crea una `VisitaGarita` con estado PROGRAMADA
- **THEN** el sistema envía un email a todos los Gestores con: nombre del inquilino, fecha, franja (hora_inicio – hora_fin) y nota si existe

### Requirement: Inquilino puede cancelar su visita
El sistema SHALL permitir al Inquilino cancelar una `VisitaGarita` propia que aún no ha ocurrido.

#### Scenario: Cancelar visita futura
- **WHEN** un Inquilino envía DELETE `/api/v1/garita/visitas/{id}` para una visita propia en estado PROGRAMADA y fecha futura
- **THEN** el sistema actualiza el estado a CANCELADA y devuelve 204

#### Scenario: Cancelar visita ya pasada
- **WHEN** un Inquilino intenta cancelar una visita cuya fecha ya pasó
- **THEN** el sistema devuelve 422 Unprocessable Entity

#### Scenario: Cancelar visita ajena
- **WHEN** un Inquilino intenta cancelar una `VisitaGarita` que no le pertenece
- **THEN** el sistema devuelve 403 Forbidden

### Requirement: Inquilino puede consultar sus visitas
El sistema SHALL exponer GET `/api/v1/garita/visitas/mis-visitas` que devuelve todas las visitas del inquilino autenticado (futuras y pasadas).

#### Scenario: Consulta de visitas propias
- **WHEN** un Inquilino llama a GET `/api/v1/garita/visitas/mis-visitas`
- **THEN** el sistema devuelve todas sus `VisitaGarita` ordenadas por fecha descendente, con el estado de cada una

### Requirement: Gestor puede ver todas las visitas del parking
El sistema SHALL exponer GET `/api/v1/garita/visitas` que devuelve todas las visitas del parking, filtrable por fecha.

#### Scenario: Gestor consulta visitas del día
- **WHEN** un Gestor llama a GET `/api/v1/garita/visitas?fecha=2026-09-15`
- **THEN** el sistema devuelve todas las `VisitaGarita` de ese día en estado PROGRAMADA con el nombre del inquilino y la franja

#### Scenario: Gestor consulta visitas sin filtro
- **WHEN** un Gestor llama a GET `/api/v1/garita/visitas` sin parámetros
- **THEN** el sistema devuelve las visitas futuras (a partir de hoy) ordenadas por fecha y hora_inicio
