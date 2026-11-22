## Context

El frontend actual usa Angular Material M3 con tokens de marca aplicados en `styles.scss`. Los componentes funcionan correctamente pero son estáticos: no hay micro-interacciones ni feedback visual de profundidad. La referencia visual acordada (JustPark.com) tiene hover states bien definidos en sus tarjetas, transiciones de ruta suaves y skeletons de carga. Este change añade esa capa sin modificar la estructura de componentes existente.

## Goals / Non-Goals

**Goals:**
- Añadir tokens de movimiento al design system global (`styles.scss`)
- Implementar hover con elevación + translateY en todas las tarjetas del catálogo público y los portales
- Reemplazar spinners por skeleton screens en listados de tarjetas
- Añadir animaciones de entrada (fade-in + slide-up con stagger) en listas
- Implementar transiciones de ruta Angular en el catálogo público y portales
- Chip animado (pulso) para incidencias con urgencia URGENTE
- Sidenav con barra animada en ítem activo

**Non-Goals:**
- Cambios en el diseño de formularios (campos de texto, selects, checkboxes)
- Rediseño de la paleta de colores o tipografía existente
- Cambios en el backend o la API
- Animaciones complejas tipo parallax o cinematográficas
- Soporte para `prefers-reduced-motion` en esta iteración (se abordará en ui-accessibility)

## Decisions

**D1 — Implementar animaciones con CSS puro + tokens, no con Angular Animations API para hover**

Las animaciones de hover (cards, botones) se implementan con `transition` y `transform` en CSS mediante las clases de token `--ph-transition-*`. Las transiciones de ruta entre páginas sí usan `@angular/animations` (ya incluido) porque requieren coordinación entre el componente que sale y el que entra.

*Alternativa descartada*: usar Angular Animations para todo — añade verbosidad en cada componente sin beneficio para los casos de hover simples.

**D2 — Skeletons como componentes standalone reutilizables, no inline**

Se crea un `SkeletonCardComponent` parametrizable (número de líneas, si incluye imagen) que reemplaza los spinners en listados. Cada componente de listado decide cuántos skeletons mostrar (típicamente 6).

*Alternativa descartada*: CSS skeleton por componente individual — genera duplicación y hace más difícil cambiar el estilo globalmente.

**D3 — Stagger en listas vía CSS `animation-delay` calculado por índice**

Las animaciones de entrada en listas se implementan con `@for (item of items; track item.id; let i = $index)` y `animation-delay: calc(i * 60ms)` como CSS inline binding. Evita añadir `@angular/animations` triggers complejos a cada listado existente.

**D4 — Sidenav barra activa con `::after` pseudo-elemento animado**

El ítem activo del sidenav muestra una barra lateral (`::after`) con `transform: scaleY(0) → scaleY(1)` al activarse. Se consigue con la clase `nav-active` ya existente, añadiendo el pseudo-elemento y su transición.

## Risks / Trade-offs

- `transform: translateY` puede causar layout shift en grids apretados → Mitigación: usar `will-change: transform` solo en hover, no de forma permanente.
- Los skeletons deben tener las mismas dimensiones que las cards reales para evitar CLS (Cumulative Layout Shift) → Las dimensiones están fijadas en el componente con las mismas alturas mínimas que las tarjetas existentes.
- Stagger con muchos ítems puede sentirse lento si la lista es larga → El delay máximo se limita a `min(i * 60ms, 300ms)` para que nunca el último ítem tarde más de 300ms.

## Migration Plan

1. Añadir tokens de movimiento a `styles.scss` — backward compatible, sin romper nada.
2. Crear `SkeletonCardComponent` en `shared/`.
3. Reemplazar spinners por skeletons en los listados, portal por portal.
4. Añadir hover a las tarjetas del catálogo público — los más visibles.
5. Extender hover al resto de portales.
6. Añadir transiciones de ruta al catálogo público.
7. Extender transiciones de ruta a los portales autenticados.
8. Chip de urgencia URGENTE animado en incidencias.
9. Sidenav barra animada activa.

No hay rollback especial: todo son estilos CSS aditivos. Revertir es quitar las clases/tokens añadidos.
