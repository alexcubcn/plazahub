## MODIFIED Requirements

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
- **THEN** the response SHALL be HTTP 403
