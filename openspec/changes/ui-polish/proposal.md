## Why

Los portales de PlazaHub son funcionales pero visualmente estáticos: las tarjetas no reaccionan al hover, las transiciones entre estados son instantáneas y la experiencia de usuario no llega al nivel de la referencia acordada (JustPark.com). La aplicación usa Angular Material M3 casi sin modificaciones sobre los tokens de marca, lo que da un aspecto genérico que no transmite la confianza y modernidad que el producto necesita para el MVP.

## What Changes

- **Micro-interacciones en tarjetas**: elevación + `translateY` al hover en todas las cards del catálogo público (alquiler y compra), listados de plazas, incidencias, pagos, contratos y comunicados.
- **Tokens de movimiento**: nuevas variables CSS `--ph-transition-fast`, `--ph-transition`, `--ph-transition-slow` y `--ph-easing-*` en el design system global.
- **Animaciones de entrada**: fade-in + slide-up al cargar listas de tarjetas (stagger por ítem).
- **Skeletons de carga**: reemplazar spinners centrados por skeleton screens en listados de tarjetas (catálogo público, admin y portales de propietario/inquilino/gestor).
- **Transiciones de ruta Angular**: fade entre páginas del catálogo público y entre secciones de cada portal.
- **Estados interactivos enriquecidos**: badges de estado de plaza con transición de color, botones con feedback de press state más pronunciado, chips de urgencia en incidencias con pulso animado cuando urgencia = URGENTE.
- **Sidenav y nav activo**: transición suave al cambiar la sección activa, ítem activo con barra lateral animada (slide-in).
- **Portal público (catálogo)**: es el escaparate del producto — recibe el tratamiento más cuidado: hero con animación de entrada, cards de plaza con imagen en hover (zoom suave), transición al hacer click en una plaza antes de navegar a la ficha.
- **Mejoras de densidad visual**: aumentar padding interior de las tarjetas, añadir separadores visuales entre secciones, mejorar el contraste de los subtítulos de cada sección.

## Capabilities

### New Capabilities

- `ui-interactions`: Micro-interacciones y animaciones de la interfaz — tokens de movimiento, hover states en tarjetas, animaciones de entrada en listas, skeletons de carga, transiciones de ruta Angular y estados animados en badges/chips.

### Modified Capabilities

- `design-tokens`: Extender con tokens de movimiento (`--ph-transition-*`, `--ph-easing-*`) y tokens de elevación para hover (`--ph-shadow-hover`).
- `shared-components`: Actualizar las clases de tarjeta compartidas y los estilos de sidenav para incorporar hover states y la barra de navegación activa animada.
- `public-catalog-shell`: Añadir animación de entrada al hero y transiciones en el grid de tarjetas del catálogo.

## Impact

- Solo frontend Angular (`plazahub-web/`). Sin cambios en backend, API ni base de datos.
- Afecta `src/styles.scss` (tokens de movimiento), `src/app/shared/` (componentes comunes y animaciones de ruta), y los shell components + listados de cada portal.
- No hay breaking changes: los estilos se añaden o sobreescriben mediante tokens CSS y clases utilitarias, sin modificar la estructura de los componentes existentes.
- Requiere `@angular/animations` (ya incluido en el proyecto) para las transiciones de ruta.
