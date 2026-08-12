# Capability: premium-modules

## Purpose

Defines the feature-flag system for premium modules per parking. Only `SUPER_ADMIN` can activate or deactivate modules. Endpoints for premium features use a reusable guard to enforce module activation before processing a request.

## Requirements

### Requirement: ModuloParking feature flags per parking
The system SHALL persist premium module activation per parking in a `ModulosParking` table: `id: Guid` (PK), `parking_id: Guid` (FK), `modulo: string` (one of `FLEX`, `BARRERAS`, `REPORTING_AVANZADO`), `activo: bool`. Only one row SHALL exist per `(parking_id, modulo)` combination.

#### Scenario: Module inactive by default
- **GIVEN** a newly created `Parking`
- **WHEN** no `ModuloParking` row exists for `modulo: "FLEX"` on that parking
- **THEN** the module SHALL be considered inactive.

### Requirement: SUPER_ADMIN activates and deactivates modules
`POST /api/v1/parkings/{parkingId}/modulos/{modulo}` and `DELETE /api/v1/parkings/{parkingId}/modulos/{modulo}` (both require `SUPER_ADMIN` role) SHALL activate or deactivate the given module for the given parking. `ADMIN` SHALL NOT be able to activate premium modules for their own parking.

#### Scenario: SUPER_ADMIN activates FLEX for a parking
- **GIVEN** an authenticated `SUPER_ADMIN`
- **WHEN** `POST /api/v1/parkings/{parkingId}/modulos/FLEX` is called
- **THEN** the response SHALL be HTTP 200 and `ModuloParking` for `(parkingId, FLEX)` SHALL have `activo: true`.

#### Scenario: ADMIN cannot activate modules
- **GIVEN** an authenticated `ADMIN` of their own parking
- **WHEN** `POST /api/v1/parkings/{parkingId}/modulos/FLEX` is called
- **THEN** the response SHALL be HTTP 403.

### Requirement: Reusable guard for premium module endpoints
A reusable authorization mechanism (e.g. `[RequireModulo("FLEX")]`) SHALL check whether the module is active for `ICurrentParkingContext.ParkingId` before allowing the request to proceed. If the module is not active, the endpoint SHALL respond HTTP 403 with a Spanish error message. This mechanism SHALL be reusable by future changes that add premium-module-gated endpoints (e.g. Change 12 — Flex parking).

#### Scenario: Endpoint blocked when module inactive
- **GIVEN** a parking without the `FLEX` module active
- **WHEN** a request hits an endpoint decorated with `[RequireModulo("FLEX")]`
- **THEN** the response SHALL be HTTP 403 with `{ "success": false, "data": null, "error": "Este módulo no está activo para este parking." }`.

#### Scenario: Endpoint allowed when module active
- **GIVEN** a parking with the `FLEX` module active
- **WHEN** a request hits an endpoint decorated with `[RequireModulo("FLEX")]`
- **THEN** the request SHALL proceed normally.
