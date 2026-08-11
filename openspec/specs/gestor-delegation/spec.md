# Spec: gestor-delegation

## Purpose

Per-spot delegation flag that lets an owner (or admin) grant a parking's gestor the ability to act on their behalf for a specific spot, and lets that delegation be revoked.

---

## Requirements

### Requirement: DelegadaAGestor flag on PlazaParking
The `PlazaParking` entity (to be fully defined in Change 4) SHALL include a `delegada_a_gestor: bool` column (default `false`). This flag grants the active gestor of the parking the ability to act on behalf of the owner for that specific plaza. Delegation is scoped to the parking's gestor — not to any specific user — meaning any new gestor assigned to the parking automatically inherits the delegation.

### Requirement: Owner delegates plaza to gestor
`POST /api/v1/spots/{spotId}/delegate` (requires `PROPIETARIO` or `ADMIN` role) SHALL set `PlazaParking.DelegadaAGestor = true` for the given spot. The authenticated user must own the spot (or be ADMIN of the parking). The response SHALL be HTTP 200 with `{ spotId, delegadaAGestor: true }`.

#### Scenario: Owner delegates their plaza
- **GIVEN** an authenticated PROPIETARIO who owns spot `spot-001`
- **WHEN** `POST /api/v1/spots/spot-001/delegate` is called
- **THEN** `spot-001.DelegadaAGestor` SHALL be `true` and HTTP 200 SHALL be returned.

#### Scenario: Owner cannot delegate a spot they don't own
- **GIVEN** an authenticated PROPIETARIO who does NOT own spot `spot-002`
- **WHEN** `POST /api/v1/spots/spot-002/delegate` is called
- **THEN** the response SHALL be HTTP 403 with `{ "success": false, "error": "No tienes permiso sobre esta plaza." }`.

#### Scenario: Admin can delegate any spot in their parking
- **GIVEN** an authenticated ADMIN for parking `parking-001`
- **WHEN** `POST /api/v1/spots/{any-spot-in-parking-001}/delegate` is called
- **THEN** the delegation SHALL succeed regardless of who owns the spot.

### Requirement: Owner revokes gestor delegation
`DELETE /api/v1/spots/{spotId}/delegate` (requires `PROPIETARIO` or `ADMIN` role) SHALL set `PlazaParking.DelegadaAGestor = false`. Authorization rules are identical to the delegate endpoint.

#### Scenario: Owner revokes delegation
- **GIVEN** spot `spot-001` with `DelegadaAGestor = true`, owned by the authenticated PROPIETARIO
- **WHEN** `DELETE /api/v1/spots/spot-001/delegate` is called
- **THEN** `spot-001.DelegadaAGestor` SHALL be `false` and HTTP 200 SHALL be returned.

### Requirement: Gestor can only act on delegated spots
When a gestor calls any spot-management endpoint (to be defined in later changes), the system SHALL filter the accessible spots to only those where `DelegadaAGestor = true` within the gestor's parking. Non-delegated spots SHALL not appear in gestor responses and SHALL return HTTP 403 if accessed directly.

#### Scenario: Gestor fetches their accessible spots
- **GIVEN** an authenticated GESTOR for parking `parking-001`
- **WHEN** `GET /api/v1/spots` is called
- **THEN** only spots with `DelegadaAGestor = true` in `parking-001` SHALL be returned.

#### Scenario: Gestor accesses a non-delegated spot directly
- **GIVEN** spot `spot-001` with `DelegadaAGestor = false`
- **WHEN** a GESTOR calls any endpoint referencing `spot-001`
- **THEN** the response SHALL be HTTP 403.
