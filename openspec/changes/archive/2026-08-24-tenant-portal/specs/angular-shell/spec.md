## MODIFIED Requirements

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
