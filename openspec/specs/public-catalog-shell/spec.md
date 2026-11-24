# Spec: public-catalog-shell

## Purpose

Shell Angular del catálogo público: layout con header y footer, navegación entre secciones, carga inicial del contexto del parking (módulos activos, plantas configuradas) y resolución de feature flags para el módulo FLEX.

---

## Requirements

### Requirement: Shell Angular con layout público y navegación

El sistema SHALL disponer de un shell Angular en `plazahub-web/` con routing raíz, un layout público compuesto por header y footer, y navegación entre las secciones del catálogo. El header SHALL mostrar el nombre del parking (obtenido de `GET /api/v1/parkings/current`) y los enlaces de navegación: "Alquiler" (`/plazas/alquiler`), "Comprar" (`/plazas/comprar`) y opcionalmente "Aparcar ahora" (`/aparcar-ahora`). El enlace "Aparcar ahora" SHALL renderizarse únicamente si el módulo `FLEX` está activo en el parking.

#### Scenario: Header muestra enlace Aparcar ahora cuando FLEX está activo

- **WHEN** el usuario carga cualquier página pública y el parking tiene el módulo `FLEX` activo
- **THEN** el header muestra el enlace "Aparcar ahora" junto a "Alquiler" y "Comprar"

#### Scenario: Header oculta Aparcar ahora cuando FLEX no está activo

- **WHEN** el usuario carga cualquier página pública y el parking NO tiene el módulo `FLEX` activo
- **THEN** el header muestra únicamente "Alquiler" y "Comprar"; el enlace "Aparcar ahora" no se renderiza

#### Scenario: Ruta raíz redirige al catálogo de alquiler

- **WHEN** el usuario accede a `/`
- **THEN** la aplicación redirige automáticamente a `/plazas/alquiler`

#### Scenario: Transición animada entre secciones del catálogo

- **WHEN** el usuario navega de `/plazas/alquiler` a `/plazas/comprar`
- **THEN** el contenido actual hace fade-out en 150ms y el nuevo contenido hace fade-in en 200ms

### Requirement: FeatureService resuelve módulos activos del parking

El sistema SHALL disponer de un `FeatureService` Angular que, al inicializar la aplicación, consulte `GET /api/v1/parkings/current` y exponga un método `isActive(modulo: string): boolean` para que cualquier componente pueda consultar si un módulo premium está activo sin repetir la llamada HTTP.

#### Scenario: FeatureService informa que FLEX no está activo

- **WHEN** `FeatureService.isActive('FLEX')` es llamado y el parking no tiene ese módulo
- **THEN** devuelve `false` y el componente que lo consulta oculta la funcionalidad correspondiente

### Requirement: Endpoint GET /api/v1/parkings/current en el backend

El sistema SHALL exponer `GET /api/v1/parkings/current` (AllowAnonymous) que devuelve la información básica del parking resuelto por tenant: `id`, `slug`, `modulosActivos` (array de strings con los módulos premium activos) y `plantas` (array de enteros con las plantas configuradas por el admin del parking). Este endpoint es el punto de entrada para que Angular inicialice el shell.

#### Scenario: Endpoint devuelve módulos activos y plantas del parking

- **WHEN** Angular hace `GET /api/v1/parkings/current` para el parking "barcelona"
- **THEN** el sistema devuelve `{ id, slug: "barcelona", modulosActivos: ["FLEX"], plantas: [-2, -1, 0] }` con los datos configurados para ese parking

### Requirement: Plantas del parking configurables por admin

El sistema SHALL almacenar las plantas disponibles del parking como un array de enteros en la entidad `Parking` (columna `jsonb`). El selector de planta en el catálogo público SHALL popularse con los valores de `plantas` devueltos por `GET /api/v1/parkings/current`, sin ningún valor hardcodeado en el frontend. Si el array está vacío, el selector de planta no se muestra.

#### Scenario: Selector de planta usa datos del parking

- **WHEN** el usuario abre `/plazas/alquiler` y el parking tiene `plantas: [-2, -1, 0]`
- **THEN** el selector de planta muestra exactamente esas tres opciones y ninguna más

### Requirement: Hero animado en la página de inicio del catálogo
La página de catálogo de alquiler (`alquiler-listado.component.ts`) SHALL incluir un hero con el título principal y subtítulo que anime su entrada con `fade-in + translateY(24px → 0)` al cargar la página. El título SHALL ser prominente (mínimo `h1` de 32px en desktop). El hero SHALL renderizarse sobre un fondo con gradiente suave usando `--ph-primary-50` a `--ph-white`.

#### Scenario: Hero animado al cargar la página
- **WHEN** el usuario navega a `/plazas/alquiler`
- **THEN** el hero SHALL aparecer con fade-in y slide-up en 400ms con easing `var(--ph-easing-out)`

#### Scenario: Hero visible en móvil
- **WHEN** el viewport es menor de 768px
- **THEN** el hero SHALL adaptarse con texto reducido pero manteniendo la animación de entrada

### Requirement: Grid de tarjetas del catálogo con hover enriquecido
Las tarjetas del catálogo de alquiler y compra SHALL implementar, además del hover de elevación estándar, un zoom suave en la imagen de la plaza (`transform: scale(1.04)` en el `img` interior) con `overflow: hidden` en el contenedor de imagen. El cursor SHALL cambiar a `pointer` en toda la tarjeta.

#### Scenario: Imagen con zoom al hacer hover en tarjeta
- **WHEN** el cursor entra sobre una tarjeta del catálogo
- **THEN** la imagen SHALL hacer zoom suave de `scale(1) → scale(1.04)` en 300ms, recortada por el contenedor

#### Scenario: Click en tarjeta navega a ficha
- **WHEN** el usuario hace clic en cualquier parte de la tarjeta
- **THEN** la aplicación navega a la ficha de detalle de la plaza
