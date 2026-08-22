## ADDED Requirements

### Requirement: Shell Angular con layout público y navegación

El sistema SHALL disponer de un shell Angular en `src/PlazaHub.Web/` con routing raíz, un layout público compuesto por header y footer, y navegación entre las secciones del catálogo. El header SHALL mostrar el nombre del parking (obtenido de `GET /api/v1/parkings/current`) y los enlaces de navegación: "Alquiler" (`/plazas/alquiler`), "Comprar" (`/plazas/comprar`) y opcionalmente "Aparcar ahora" (`/aparcar-ahora`). El enlace "Aparcar ahora" SHALL renderizarse únicamente si el módulo `FLEX` está activo en el parking.

#### Scenario: Header muestra enlace Aparcar ahora cuando FLEX está activo

- **WHEN** el usuario carga cualquier página pública y el parking tiene el módulo `FLEX` activo
- **THEN** el header muestra el enlace "Aparcar ahora" junto a "Alquiler" y "Comprar"

#### Scenario: Header oculta Aparcar ahora cuando FLEX no está activo

- **WHEN** el usuario carga cualquier página pública y el parking NO tiene el módulo `FLEX` activo
- **THEN** el header muestra únicamente "Alquiler" y "Comprar"; el enlace "Aparcar ahora" no se renderiza

#### Scenario: Ruta raíz redirige al catálogo de alquiler

- **WHEN** el usuario accede a `/`
- **THEN** la aplicación redirige automáticamente a `/plazas/alquiler`

### Requirement: FeatureService resuelve módulos activos del parking

El sistema SHALL disponer de un `FeatureService` Angular que, al inicializar la aplicación, consulte `GET /api/v1/parkings/current` y exponga un método `isActive(modulo: string): boolean` para que cualquier componente pueda consultar si un módulo premium está activo sin repetir la llamada HTTP.

#### Scenario: FeatureService informa que FLEX no está activo

- **WHEN** `FeatureService.isActive('FLEX')` es llamado y el parking no tiene ese módulo
- **THEN** devuelve `false` y el componente que lo consulta oculta la funcionalidad correspondiente

### Requirement: Endpoint GET /api/v1/parkings/current en el backend

El sistema SHALL exponer `GET /api/v1/parkings/current` (AllowAnonymous) que devuelve la información básica del parking resuelto por tenant: `id`, `slug`, `nombre` (cuando exista), `modulosActivos` (array de strings con los módulos premium activos). Este endpoint es el punto de entrada para que Angular inicialice el shell.

#### Scenario: Endpoint devuelve módulos activos del parking

- **WHEN** Angular hace `GET /api/v1/parkings/current` para el parking "barcelona"
- **THEN** el sistema devuelve `{ id, slug: "barcelona", modulosActivos: ["FLEX"] }` si el módulo está activo, o `modulosActivos: []` si no hay ninguno
