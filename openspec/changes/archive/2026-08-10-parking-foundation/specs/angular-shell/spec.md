## ADDED Requirements

### Requirement: Angular project uses standalone components with lazy-loaded portals
The Angular project SHALL use standalone components (Angular 17+ API) with a root `AppComponent` and a router configuration defining lazy-loaded route groups for each portal: `public`, `auth`, `propietario`, `inquilino`, `gestor`, `admin`, and `superadmin`. Each portal SHALL be a separate lazy-loaded module with its own layout shell component.

#### Scenario: User navigates to owner portal route
- **WHEN** a user navigates to `/propietario/plazas`
- **THEN** only the `propietario` module bundle SHALL be loaded, not the bundles for other portals.

#### Scenario: Unknown route accessed
- **WHEN** a user navigates to a route that does not exist
- **THEN** the router SHALL redirect to `/` (public home).

### Requirement: Angular Material configured as the UI component library
Angular Material SHALL be installed and configured with a custom theme. The primary color SHALL be deep blue (`#1E3A5F`) and the accent color SHALL be cyan (`#00B4D8`). The `MatSnackBarModule`, `MatDialogModule`, `MatButtonModule`, `MatIconModule`, and `MatToolbarModule` SHALL be imported in the shared module.

#### Scenario: Material components render with custom theme
- **WHEN** the Angular application loads in a browser
- **THEN** Angular Material components SHALL render using the PlazaHub custom color theme, not the default indigo/pink theme.

### Requirement: Empty guards scaffold in place
Three guard functions SHALL exist as empty stubs: `authGuard` (checks authenticated user), `roleGuard` (checks user role), and `featureGuard` (checks parking module flag). Each SHALL return `true` unconditionally until implemented in Change 2. They SHALL be applied to the relevant route configurations from the start.

#### Scenario: Guard applied to protected route
- **WHEN** a user navigates to `/propietario/plazas` with `authGuard` applied
- **THEN** the guard SHALL return `true` and allow navigation (stub behavior until Change 2 implements real auth).

### Requirement: HTTP client configured with base URL interceptor
An `HttpInterceptor` SHALL prepend the API base URL (read from `environment.apiUrl`) to all relative API requests. The environment files SHALL define `apiUrl: 'http://localhost:5001'` for development and the production URL for production.

#### Scenario: Angular service makes API call with relative URL
- **WHEN** an Angular service calls `http.get('/api/v1/health')`
- **THEN** the interceptor SHALL send the request to `http://localhost:5001/api/v1/health` in development.

### Requirement: Proxy configuration for local development
A `proxy.conf.json` SHALL redirect requests from the Angular dev server (`/api/**`) to the .NET API at `http://localhost:5001`. This SHALL eliminate CORS issues during local development.

#### Scenario: Angular dev server proxies API request
- **WHEN** Angular running on port 4200 makes a request to `/api/v1/health`
- **THEN** the dev server SHALL forward the request to `http://localhost:5001/api/v1/health` without a CORS error.
