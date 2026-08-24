# Spec: angular-shell

## Purpose

Angular frontend shell for PlazaHub — standalone components, lazy-loaded portal routing, Angular Material theming, auth-aware HTTP interceptor, development proxy, and route guards (real `authGuard`/`roleGuard`, `featureGuard` stub pending Change 12).

---

## Requirements

### Requirement: Angular project uses standalone components with lazy-loaded portals
The Angular project SHALL use standalone components (Angular 17+ API) with a root `AppComponent` and a router configuration defining lazy-loaded route groups for each portal: `public`, `auth`, `propietario`, `inquilino`, `gestor`, `admin`, and `superadmin`. Each portal SHALL be a separate lazy-loaded module with its own layout shell component.

#### Scenario: User navigates to owner portal route
- **WHEN** a user navigates to `/propietario/plazas`
- **THEN** only the `propietario` module bundle SHALL be loaded, not the bundles for other portals.

#### Scenario: Unknown route accessed
- **WHEN** a user navigates to a route that does not exist
- **THEN** the router SHALL redirect to `/` (public home).

#### Scenario: Owner portal has full lazy-loaded children
- **WHEN** the Angular router resolves the `/propietario` path
- **THEN** it SHALL load child routes from `propietario.routes.ts` covering dashboard, plazas, contratos, pagos, comunicados, reuniones, documentos, directorio, incidencias and sugerencias.

#### Scenario: Tenant portal has full lazy-loaded children
- **WHEN** the Angular router resolves the `/inquilino` path
- **THEN** it SHALL load child routes from `inquilino.routes.ts` covering dashboard, contrato, pagos, comunicados, reuniones, documentos, directorio, incidencias and sugerencias.

### Requirement: Angular Material configured as the UI component library
Angular Material SHALL be installed and configured with un tema personalizado definido en `theme.scss` e importado en `styles.scss`. El tema SHALL usar la paleta de colores PlazaHub definida en `design-tokens` spec: primary `#1E5FAD`, accent/tertiary `#00A878`. El tema SHALL ser Angular Material 3 (M3). Las variables CSS globales de `design-tokens` SHALL cargarse antes del tema Material para que los componentes puedan referenciarlas. Los módulos `MatSnackBarModule`, `MatDialogModule`, `MatButtonModule`, `MatIconModule` y `MatToolbarModule` SHALL estar disponibles en el shared module.

#### Scenario: Material components render with custom theme
- **WHEN** la aplicación Angular carga en un navegador
- **THEN** los componentes Angular Material SHALL renderizar usando la paleta PlazaHub (`#1E5FAD` como primary), no el tema índigo/rosa por defecto.

#### Scenario: Variables CSS disponibles globalmente
- **WHEN** cualquier componente usa `var(--ph-primary)` en sus estilos
- **THEN** el navegador SHALL resolver el valor `#1E5FAD` correctamente.

### Requirement: authGuard verifies a valid access token
`authGuard` SHALL check whether `AuthService.isAuthenticated()` returns `true`. If the user is NOT authenticated, it SHALL redirect to `/auth/login` and return `false`. If authenticated, it SHALL return `true`.

#### Scenario: Unauthenticated user accesses protected route
- **WHEN** a user without a valid token navigates to `/propietario/plazas`
- **THEN** `authGuard` SHALL redirect them to `/auth/login` and block navigation.

#### Scenario: Authenticated user accesses protected route
- **WHEN** a user with a valid token navigates to `/propietario/plazas`
- **THEN** `authGuard` SHALL return `true` and allow navigation.

### Requirement: roleGuard verifies user role
`roleGuard` SHALL read the required role(s) from the route's `data.roles` array and check whether `AuthService.hasRole(role)` matches any of them. If the user lacks the required role, it SHALL redirect to `/auth/login` and return `false`.

#### Scenario: PROPIETARIO accessing propietario portal
- **GIVEN** a user with role `PROPIETARIO` and `authGuard` and `roleGuard` (roles: ['PROPIETARIO', 'ADMIN', 'SUPER_ADMIN']) applied
- **WHEN** they navigate to `/propietario/plazas`
- **THEN** both guards SHALL pass and navigation SHALL proceed.

#### Scenario: INQUILINO attempting to access propietario portal
- **GIVEN** a user with role `INQUILINO`
- **WHEN** they navigate to `/propietario/plazas`
- **THEN** `roleGuard` SHALL redirect to `/auth/login` and return `false`.

### Requirement: featureGuard remains a stub
`featureGuard` SHALL continue to return `true` unconditionally until module feature flags are implemented (Change 12 — FLEX module). Its signature SHALL be updated to accept `data.feature` from route data so it is wired up for future implementation.

### Requirement: HTTP client configured with auth interceptor
The `apiUrlInterceptor` from Change 1 SHALL be replaced by `authInterceptor` (defined in `angular-auth` spec). `app.config.ts` SHALL be updated to use `withInterceptors([authInterceptor])`. The base URL prepending behavior SHALL be preserved inside `authInterceptor`.

#### Scenario: Angular service makes API call with relative URL
- **WHEN** an Angular service calls `http.get('/api/v1/health')`
- **THEN** the interceptor SHALL send the request to `http://localhost:5001/api/v1/health` in development.

### Requirement: Proxy configuration for local development
A `proxy.conf.json` SHALL redirect requests from the Angular dev server (`/api/**`) to the .NET API at `http://localhost:5001`. This SHALL eliminate CORS issues during local development.

#### Scenario: Angular dev server proxies API request
- **WHEN** Angular running on port 4200 makes a request to `/api/v1/health`
- **THEN** the dev server SHALL forward the request to `http://localhost:5001/api/v1/health` without a CORS error.
