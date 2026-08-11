# Spec: dotnet-solution

## Purpose

.NET solution structure for PlazaHub — modular monolith project layout, SharedKernel base types, and code convention rules.

---

## Requirements

### Requirement: Solution follows modular monolith structure
The solution SHALL be organized into five projects: `PlazaHub.Api`, `PlazaHub.Domain`, `PlazaHub.Application`, `PlazaHub.Infrastructure`, and `PlazaHub.SharedKernel`, plus `PlazaHub.UnitTests` and `PlazaHub.IntegrationTests`. Domain modules SHALL be organized as subdirectories within each project (e.g., `Domain/Parking/`, `Domain/Community/`), not as separate projects.

#### Scenario: Project dependency direction
- **WHEN** a developer adds a reference between projects
- **THEN** the allowed directions are: Api → Application → Domain, Infrastructure → Application, Infrastructure → Domain, all projects → SharedKernel. References in the reverse direction SHALL be rejected by the build.

#### Scenario: New domain module added
- **WHEN** a new domain module is introduced (e.g., Community)
- **THEN** it SHALL be placed as a subdirectory within each relevant project layer (Domain/Community, Application/Community, Infrastructure/Community) without creating a new .csproj file.

### Requirement: SharedKernel provides base types
`PlazaHub.SharedKernel` SHALL provide: `BaseEntity<TId>` with `Id`, `CreatedAt`, `UpdatedAt`; `AuditableEntity` extending `BaseEntity` with `CreatedBy` and `UpdatedBy`; `Result<T>` and `Result` for operation outcomes without exceptions; `PagedResult<T>` for paginated responses.

#### Scenario: Operation returns failure without exception
- **WHEN** an application service encounters a business rule violation
- **THEN** it SHALL return `Result.Failure("error message")` instead of throwing an exception, and the caller SHALL handle the failure without a try/catch.

### Requirement: Code conventions enforced
All C# code SHALL use English for identifiers (classes, methods, variables, properties). All UI text, API error messages, and email content SHALL be in Spanish. The solution SHALL include an `.editorconfig` file enforcing consistent formatting.

#### Scenario: New class created
- **WHEN** a developer creates a new class
- **THEN** the class name, method names, and property names SHALL be in English, and any user-facing string literals SHALL be in Spanish.
