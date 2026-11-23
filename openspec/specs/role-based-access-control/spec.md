# Spec: role-based-access-control

## Purpose

Role-based access control for PlazaHub's 6 roles, seeded in ASP.NET Identity, enforced via endpoint authorization guards and a portal access matrix.

---

## Requirements

### Requirement: Five roles registered in ASP.NET Identity
The system SHALL register exactly six roles at application startup via a database seed: `SUPER_ADMIN`, `ADMIN`, `GESTOR`, `VIGILANTE`, `PROPIETARIO`, `INQUILINO`. These roles SHALL be stored in the `AspNetRoles` table and seeded idempotently (safe to run multiple times). No other roles SHALL exist in the system.

#### Scenario: Roles are seeded on first startup
- **GIVEN** a fresh database with no roles
- **WHEN** the application starts
- **THEN** the `AspNetRoles` table SHALL contain exactly 6 rows with the above names.

#### Scenario: Seed is idempotent
- **GIVEN** the application has already seeded roles including VIGILANTE
- **WHEN** the application restarts
- **THEN** no duplicate roles SHALL be created and no error SHALL be thrown.

### Requirement: SUPER_ADMIN user seed
The system SHALL create a SUPER_ADMIN user on first startup if none exists, using credentials from environment variables `SuperAdmin:Email` and `SuperAdmin:Password`. This user SHALL have `ParkingId = null` (no parking affiliation). If the environment variables are missing or empty, startup SHALL fail with a clear error message.

#### Scenario: SUPER_ADMIN created on first startup
- **GIVEN** no SUPER_ADMIN user exists in the database
- **WHEN** the application starts with valid `SuperAdmin:Email` and `SuperAdmin:Password` configured
- **THEN** a user with role `SUPER_ADMIN` and `IsActive = true` SHALL be created.

### Requirement: Endpoint authorization guards
All API endpoints (except login, refresh, validate-invite, and health) SHALL require a valid JWT Bearer token (`[Authorize]`). Specific endpoints SHALL additionally restrict access by role using `[Authorize(Roles = "ROLE_NAME")]`. Unauthorized requests SHALL return HTTP 401; forbidden role requests SHALL return HTTP 403. Both SHALL use the `ApiResponse<T>` envelope format.

#### Scenario: Accessing a protected endpoint without token
- **WHEN** `GET /api/v1/users` is called without an `Authorization` header
- **THEN** the response SHALL be HTTP 401 with `{ "success": false, "error": "No autorizado." }`.

#### Scenario: Accessing an admin-only endpoint with PROPIETARIO role
- **WHEN** a user with role `PROPIETARIO` calls an endpoint decorated with `[Authorize(Roles = "ADMIN,SUPER_ADMIN")]`
- **THEN** the response SHALL be HTTP 403 with `{ "success": false, "error": "No tienes permiso para realizar esta acción." }`.

#### Scenario: SUPER_ADMIN can call admin-only endpoints
- **WHEN** a user with role `SUPER_ADMIN` calls an endpoint decorated with `[Authorize(Roles = "ADMIN,SUPER_ADMIN")]`
- **THEN** the request SHALL proceed normally (not blocked by role check).

### Requirement: Role hierarchy access matrix
The access matrix for the portals SHALL be:
- `/superadmin/*` — `SUPER_ADMIN` only
- `/admin/*` — `ADMIN` or `SUPER_ADMIN`
- `/gestor/*` — `GESTOR`, `ADMIN`, or `SUPER_ADMIN`
- `/vigilante/*` — `VIGILANTE` only (ADMIN/SUPER_ADMIN access the portal via /admin, not /vigilante)
- `/propietario/*` — `PROPIETARIO`, `ADMIN`, or `SUPER_ADMIN`
- `/inquilino/*` — `INQUILINO`, `PROPIETARIO`, `ADMIN`, or `SUPER_ADMIN`

#### Scenario: VIGILANTE accesses their portal
- **GIVEN** a user authenticated with role `VIGILANTE`
- **WHEN** they navigate to `/vigilante`
- **THEN** access SHALL be granted

#### Scenario: VIGILANTE cannot access gestor portal
- **GIVEN** a user authenticated with role `VIGILANTE`
- **WHEN** they call any endpoint under `/gestor/`
- **THEN** the response SHALL be HTTP 403

#### Scenario: Tenant cannot access owner portal
- **GIVEN** a user authenticated with role `INQUILINO`
- **WHEN** they call any endpoint under `/propietario/`
- **THEN** the response SHALL be HTTP 403.

### Requirement: ApplicationUser entity
`ApplicationUser : IdentityUser` SHALL add the following properties:
- `FullName: string` (required, max 150 chars)
- `ParkingId: Guid?` (nullable — null for SUPER_ADMIN)
- `IsActive: bool` (default true)
- `CreatedAt: DateTime`

The `ParkingId` claim SHALL be included in the JWT as `parking_id` (empty string if null). This claim drives multi-tenant filtering in subsequent changes.

#### Scenario: SUPER_ADMIN has no parking_id claim
- **GIVEN** a SUPER_ADMIN user with `ParkingId = null`
- **WHEN** they log in
- **THEN** the JWT SHALL contain `"parking_id": ""`.
