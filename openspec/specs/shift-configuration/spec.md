# Capability: shift-configuration

## Purpose

Defines the persistence and management of shift configuration per parking. This capability only covers storing the configuration (number of shifts, schedules JSON). Operational shift logic (opening/closing shifts, cash reconciliation) is deferred to Change 9 — `gestor-shifts`.

## Requirements

### Requirement: ConfiguracionTurnos persisted per parking
The system SHALL persist shift configuration per parking in a `ConfiguracionesTurnos` table: `id: Guid` (PK), `parking_id: Guid` (FK, unique — one configuration per parking), `num_turnos: int`, `horarios_json: string`. The `horarios_json` field SHALL store a JSON array of shift schedule objects, each with the structure: `{ "numero": int, "nombre": string, "horaInicio": "HH:mm", "horaFin": "HH:mm" }`. Example for a 2-shift parking: `[{"numero":1,"nombre":"Mañana","horaInicio":"07:00","horaFin":"15:00"},{"numero":2,"nombre":"Tarde","horaInicio":"15:00","horaFin":"23:00"}]`. The number of elements in `horarios_json` SHOULD match `num_turnos`. This information is informational for the ADMIN and used by the GESTOR portal to display expected shift hours; it does NOT restrict shift opening/closing times at the API level.

#### Scenario: Parking without configuration
- **GIVEN** a newly created `Parking`
- **WHEN** no `ConfiguracionTurnos` row exists for it
- **THEN** `GET /api/v1/parkings/{parkingId}/configuracion-turnos` SHALL return HTTP 200 with `data: null`.

#### Scenario: ADMIN sets shift configuration with valid horarios_json
- **GIVEN** an authenticated `ADMIN` of parking `parking-001`
- **WHEN** `PUT /api/v1/parkings/parking-001/configuracion-turnos` is called with `{ numTurnos: 2, horariosJson: "[{\"numero\":1,\"nombre\":\"Mañana\",\"horaInicio\":\"07:00\",\"horaFin\":\"15:00\"},{\"numero\":2,\"nombre\":\"Tarde\",\"horaInicio\":\"15:00\",\"horaFin\":\"23:00\"}]" }`
- **THEN** the response SHALL be HTTP 200 and the configuration SHALL be persisted for `parking-001`.

### Requirement: ADMIN manages shift configuration for their parking
`GET /api/v1/parkings/{parkingId}/configuracion-turnos` and `PUT /api/v1/parkings/{parkingId}/configuracion-turnos` SHALL require `ADMIN` or `SUPER_ADMIN` role. `ADMIN` SHALL only be able to manage the configuration for their own `parking_id` (from the resolved tenant); attempting to manage another parking's configuration SHALL return HTTP 403.

#### Scenario: ADMIN sets shift configuration
- **GIVEN** an authenticated `ADMIN` of parking `parking-001`
- **WHEN** `PUT /api/v1/parkings/parking-001/configuracion-turnos` is called with `{ numTurnos: 2, horariosJson: "..." }`
- **THEN** the response SHALL be HTTP 200 and the configuration SHALL be persisted for `parking-001`.

#### Scenario: ADMIN cannot manage another parking's configuration
- **GIVEN** an authenticated `ADMIN` of parking `parking-001`
- **WHEN** `PUT /api/v1/parkings/parking-002/configuracion-turnos` is called
- **THEN** the response SHALL be HTTP 403.
