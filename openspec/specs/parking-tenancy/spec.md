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
`POST /api/v1/parkings` (requires `SUPER_ADMIN` role) SHALL accept `{ slug, dominioCustom, plan, adminId }`, validate `slug` is unique and lowercase alphanumeric with hyphens only, and create the `Parking`. On success it SHALL return HTTP 201 with the created parking.

#### Scenario: SUPER_ADMIN creates a valid parking
- **GIVEN** an authenticated `SUPER_ADMIN`
- **WHEN** `POST /api/v1/parkings` is called with `{ slug: "barcelona", plan: "ESTANDAR", adminId: "admin-user-id" }`
- **THEN** the response SHALL be HTTP 201 with the created parking, including its generated `id`.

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
