# Spec: api-infrastructure

## Purpose

ASP.NET Core Web API infrastructure for PlazaHub — versioned routes, standardized response envelope, global exception middleware, Swagger/OpenAPI documentation, CORS policy, and health check endpoint.

---

## Requirements

### Requirement: All API routes versioned under /api/v1/
Every API endpoint SHALL be prefixed with `/api/v1/`. API versioning SHALL be implemented using `Asp.Versioning` and declared via route attributes. The default version SHALL be 1.0.

#### Scenario: Client calls a versioned endpoint
- **WHEN** a client sends `GET /api/v1/health`
- **THEN** the server SHALL respond with HTTP 200 and the current API version in the response.

#### Scenario: Client calls unversioned path
- **WHEN** a client sends a request to a path without the `/api/v1/` prefix
- **THEN** the server SHALL respond with HTTP 404.

### Requirement: Standardized response envelope
All API responses SHALL use a consistent JSON envelope: `{ "success": bool, "data": object|null, "error": string|null }`. Success responses SHALL set `success: true` and populate `data`. Error responses SHALL set `success: false`, `data: null`, and a Spanish-language error message in `error`.

#### Scenario: Successful operation response
- **WHEN** a controller action completes successfully
- **THEN** the response body SHALL be `{ "success": true, "data": <payload>, "error": null }` with HTTP 200 or 201.

#### Scenario: Business error response
- **WHEN** an application service returns `Result.Failure("mensaje de error")`
- **THEN** the controller SHALL respond with HTTP 422 and `{ "success": false, "data": null, "error": "mensaje de error" }`.

### Requirement: Global exception middleware
An ASP.NET Core middleware SHALL catch all unhandled exceptions before they reach the client. It SHALL log the full exception and return a standardized error envelope with HTTP 500 and a generic Spanish message. Stack traces SHALL NOT be included in production responses.

#### Scenario: Unhandled exception in controller
- **WHEN** an unhandled exception is thrown during request processing
- **THEN** the middleware SHALL log the exception with full details, and the client SHALL receive `{ "success": false, "data": null, "error": "Ha ocurrido un error interno. Por favor, inténtelo de nuevo." }` with HTTP 500.

### Requirement: Swagger/OpenAPI documentation enabled in development
Swagger UI SHALL be available at `/swagger` when the application runs in Development environment. All endpoints SHALL be documented with XML comments. The Swagger spec SHALL be available at `/swagger/v1/swagger.json`.

#### Scenario: Developer accesses Swagger in development
- **WHEN** the API runs in Development mode and a developer navigates to `/swagger`
- **THEN** Swagger UI SHALL render with all available endpoints grouped by controller.

#### Scenario: Swagger disabled in production
- **WHEN** the API runs in Production environment
- **THEN** requests to `/swagger` SHALL return HTTP 404.

### Requirement: CORS configured for Angular frontend
CORS SHALL allow requests from `http://localhost:4200` in development. In production, allowed origins SHALL be read from `Cors:AllowedOrigins` configuration. Credentials SHALL be allowed.

#### Scenario: Angular dev server calls API
- **WHEN** Angular running on `http://localhost:4200` sends a request to the API
- **THEN** the response SHALL include the appropriate CORS headers and the browser SHALL not block the response.

### Requirement: Health check endpoint
The API SHALL expose `GET /api/v1/health` returning the application status and database connectivity. No authentication required.

#### Scenario: Health check with healthy database
- **WHEN** `GET /api/v1/health` is called and PostgreSQL is reachable
- **THEN** the response SHALL be HTTP 200 with `{ "success": true, "data": { "status": "healthy", "database": "connected" }, "error": null }`.

#### Scenario: Health check with unreachable database
- **WHEN** `GET /api/v1/health` is called and PostgreSQL is not reachable
- **THEN** the response SHALL be HTTP 503 with `{ "success": false, "data": { "status": "unhealthy", "database": "disconnected" }, "error": null }`.
