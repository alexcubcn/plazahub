# Capability: parking-tenancy

## Purpose

Defines the `Parking` entity as the multi-tenant root of the system. Every parking represents an isolated tenant with its own slug (subdomain), plan, and admin user. All other domain data is scoped to a `parking_id`.

## Requirements

### Requirement: Parking entity as multi-tenant root
The system SHALL persist parkings in a `Parkings` table with columns: `id: Guid` (PK), `slug: string` (unique, lowercase, used as subdomain), `dominio_custom: string?` (nullable), `plan: string` (`ESTANDAR` or `PREMIUM`), `admin_id: string` (FK to `AspNetUsers`), plus `created_at`/`updated_at` from `AuditableEntity`. `ApplicationUser.ParkingId` SHALL be a real foreign key referencing `Parkings.Id` (nullable, `null` only for `SUPER_ADMIN` users).

#### Scenario: Parking persisted with unique slug
- **WHEN** a `Parking` is created with `slug: "barcelona"`
- **THEN** it SHALL be persisted with that slug, and creating a second `Parking` with the same slug SHALL fail with a uniqueness constraint violation.

#### Scenario: User references a valid parking
- **GIVEN** a `Parking` with `id: "parking-001"`
- **WHEN** an `ApplicationUser` is created with `ParkingId: "parking-001"`
- **THEN** the foreign key SHALL be valid and the user SHALL be associated with that parking.

### Requirement: SUPER_ADMIN creates parkings
`POST /api/v1/parkings` (requires `SUPER_ADMIN` role) SHALL accept `{ slug, dominioCustom?, plan, adminEmail }` — reemplazando `adminId` por `adminEmail`. El sistema SHALL validar que `slug` es único y lowercase alfanumérico con guiones. Al crear el parking: (1) se persiste con `AdminId = null`; (2) se crea una `InvitacionRegistro` con `rolDestino = ADMIN` y `parkingId` del parking recién creado; (3) se envía el email de invitación vía SendGrid. El campo `adminEmail` se almacena en la invitación, no en la entidad `Parking`. On success SHALL return HTTP 201 with the created parking.

#### Scenario: SUPER_ADMIN crea parking con adminEmail
- **GIVEN** un SUPER_ADMIN autenticado
- **WHEN** `POST /api/v1/parkings` se llama con `{ slug: "valencia", plan: "ESTANDAR", adminEmail: "admin@valencia.com" }`
- **THEN** la respuesta SHALL ser HTTP 201, el parking se crea con `AdminId = null`, y se envía un email de invitación a "admin@valencia.com" con rol ADMIN

#### Scenario: Admin acepta invitación y se vincula al parking
- **GIVEN** un admin que recibe una invitación de tipo ADMIN para parkingId X
- **WHEN** acepta la invitación en `POST /api/v1/invitations/accept`
- **THEN** su cuenta se crea con `ParkingId = X` y `parking.AdminId` se actualiza con su nuevo userId

#### Scenario: Non-SUPER_ADMIN cannot create a parking
- **GIVEN** an authenticated user with role `ADMIN`
- **WHEN** `POST /api/v1/parkings` is called
- **THEN** the response SHALL be HTTP 403.

#### Scenario: Duplicate slug rejected
- **GIVEN** an existing `Parking` with `slug: "barcelona"`
- **WHEN** `POST /api/v1/parkings` is called with `slug: "barcelona"` again
- **THEN** the response SHALL be HTTP 422 with `{ "success": false, "data": null, "error": "Ya existe un parking con ese subdominio." }`.

### Requirement: SUPER_ADMIN lists all parkings
`GET /api/v1/parkings` (requires `SUPER_ADMIN` role) SHALL return all parkings in the system, regardless of tenant. This is the only endpoint that SHALL return data across multiple parkings — all other endpoints SHALL be scoped to the resolved tenant.

#### Scenario: SUPER_ADMIN views global parking list
- **GIVEN** 3 parkings exist in the system
- **WHEN** an authenticated `SUPER_ADMIN` calls `GET /api/v1/parkings`
- **THEN** the response SHALL be HTTP 200 with all 3 parkings.

### Requirement: Estado de invitación en respuesta de parkings
`GET /api/v1/parkings` SHALL incluir en cada parking los campos `adminEmail: string?` y `adminInvitacionPendiente: bool`. `adminInvitacionPendiente` SHALL ser `true` cuando `AdminId` es null y existe una `InvitacionRegistro` activa (no expirada, no usada) con `rolDestino = ADMIN` para ese parking.

#### Scenario: Parking con invitación pendiente
- **GIVEN** un parking recién creado con adminEmail "admin@parking.com" e `AdminId = null`
- **WHEN** `GET /api/v1/parkings` es llamado por el SUPER_ADMIN
- **THEN** ese parking SHALL tener `adminInvitacionPendiente: true` y `adminEmail: "admin@parking.com"`

#### Scenario: Parking con admin activo
- **GIVEN** un parking cuyo admin ya aceptó la invitación (AdminId != null)
- **WHEN** `GET /api/v1/parkings` es llamado
- **THEN** ese parking SHALL tener `adminInvitacionPendiente: false`
