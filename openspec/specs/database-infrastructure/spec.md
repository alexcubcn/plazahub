# Spec: database-infrastructure

## Purpose

Database infrastructure for PlazaHub — PostgreSQL via EF Core with Npgsql, Code First migrations, local Docker Compose setup, and base entity auditing.

---

## Requirements

### Requirement: AppDbContext configured for PostgreSQL
The system SHALL use a single `AppDbContext` inheriting from `IdentityDbContext` configured with Npgsql as the PostgreSQL provider. The connection string SHALL be read from `ConnectionStrings:Default` in `appsettings.json` and overridable via environment variable `ConnectionStrings__Default`.

#### Scenario: Application starts with valid connection string
- **WHEN** the API starts with a reachable PostgreSQL instance and a valid connection string
- **THEN** EF Core SHALL connect successfully and pending migrations SHALL be applied automatically on startup in development mode.

#### Scenario: Application starts with missing connection string
- **WHEN** the API starts without a configured connection string
- **THEN** the application SHALL fail fast on startup with a clear error message indicating the missing configuration.

### Requirement: Migrations managed via EF Core CLI
All schema changes SHALL be made through EF Core Code First migrations stored in `src/PlazaHub.Infrastructure/Persistence/Migrations/`. Migrations SHALL never be edited after being applied to any environment.

#### Scenario: Developer adds a migration
- **WHEN** a developer runs `dotnet ef migrations add <name> --project src/PlazaHub.Infrastructure --startup-project src/PlazaHub.Api`
- **THEN** a new timestamped migration file SHALL be created in the Migrations directory reflecting only the model changes since the last migration.

#### Scenario: Migration applied to database
- **WHEN** `dotnet ef database update` is executed against a target database
- **THEN** all pending migrations SHALL be applied in order and the `__EFMigrationsHistory` table SHALL record each applied migration.

### Requirement: Docker Compose provides local PostgreSQL
A `docker-compose.yml` in the repository root SHALL define a PostgreSQL 16 service with database `plazahub_dev`, user `plazahub`, and password `plazahub_dev` exposed on port 5432.

#### Scenario: Developer sets up local environment
- **WHEN** a developer runs `docker compose up -d` from the repository root
- **THEN** a PostgreSQL instance SHALL be available at `localhost:5432` with the configured credentials within 10 seconds.

### Requirement: Base entity auditing
All domain entities SHALL extend `AuditableEntity` which automatically populates `CreatedAt` and `UpdatedAt` timestamps via EF Core `SaveChanges` override. `CreatedAt` SHALL be set on insert only. `UpdatedAt` SHALL be updated on every save.

#### Scenario: Entity saved for the first time
- **WHEN** a new entity is saved via `AppDbContext.SaveChangesAsync()`
- **THEN** `CreatedAt` SHALL be set to UTC now and `UpdatedAt` SHALL equal `CreatedAt`.

#### Scenario: Entity updated
- **WHEN** an existing entity is modified and saved
- **THEN** `UpdatedAt` SHALL be set to UTC now and `CreatedAt` SHALL remain unchanged.
