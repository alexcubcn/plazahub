# Capability: ui-interactions

## Purpose

Define las interacciones visuales y animaciones de la interfaz Angular de PlazaHub: hover en tarjetas, animaciones de entrada en listas, skeleton screens, chip de urgencia con pulso y transiciones de ruta en el catálogo público.

## Requirements

### Requirement: Hover con elevación en tarjetas de listado
Todas las tarjetas de plaza, pago, contrato, incidencia y comunicado SHALL implementar un estado hover que aplique `transform: translateY(-3px)` y aumente la sombra a `--ph-shadow-lg`. La transición SHALL durar `var(--ph-transition)` (200ms) con easing `var(--ph-easing-out)`. La tarjeta SHALL volver a su estado de reposo al quitar el cursor.

#### Scenario: Hover en tarjeta del catálogo de alquiler
- **WHEN** el cursor entra sobre una tarjeta de plaza en `/plazas/alquiler`
- **THEN** la tarjeta SHALL elevarse 3px y aumentar su sombra en 200ms

#### Scenario: Vuelta al reposo al quitar cursor
- **WHEN** el cursor sale de una tarjeta elevada
- **THEN** la tarjeta SHALL volver a su posición y sombra originales en 200ms

### Requirement: Animación de entrada en listas de tarjetas
Los listados de tarjetas (catálogo de alquiler, catálogo de compra, listados en portales) SHALL animar la entrada de cada tarjeta con `fade-in + translateY(16px → 0)`. El stagger SHALL ser de `60ms` por ítem con un máximo acumulado de `300ms` para listas largas.

#### Scenario: Carga inicial del catálogo
- **WHEN** el catálogo de alquiler termina de cargar y renderiza las tarjetas
- **THEN** las tarjetas SHALL aparecer secuencialmente con fade-in y slide-up, empezando por la primera

#### Scenario: Límite de stagger en listas largas
- **WHEN** una lista tiene más de 5 ítems
- **THEN** el delay del ítem N SHALL ser `min(N * 60ms, 300ms)`, evitando que ítems tardíos esperen más de 300ms

### Requirement: Skeleton screens en listados de tarjetas
Los componentes de listado SHALL mostrar `SkeletonCardComponent` durante la carga en lugar de un spinner centrado. El número de skeletons SHALL ser 6 por defecto (configurable vía `@Input() count`). Los skeletons SHALL tener las mismas dimensiones mínimas que las tarjetas reales para evitar CLS.

#### Scenario: Listado cargando muestra skeletons
- **WHEN** el componente está esperando la respuesta de la API
- **THEN** SHALL mostrar 6 skeleton cards con la forma aproximada de una tarjeta de plaza

#### Scenario: Skeletons desaparecen al llegar los datos
- **WHEN** la API responde con datos
- **THEN** los skeletons SHALL reemplazarse por las tarjetas reales con la animación de entrada

### Requirement: Chip con pulso animado para urgencia URGENTE
Los chips de urgencia en incidencias SHALL mostrar un pulso CSS (`box-shadow` expandiéndose y desvaneciéndose en loop) cuando la urgencia sea `URGENTE`. La animación SHALL iterar indefinidamente con duración de `1.5s`.

#### Scenario: Chip urgente con pulso visible
- **WHEN** se renderiza el chip de urgencia de una incidencia con `urgencia = 'URGENTE'`
- **THEN** el chip SHALL mostrar una animación de pulso en su color de error (`--ph-error`) de forma continua

#### Scenario: Chip no urgente sin animación
- **WHEN** se renderiza un chip con `urgencia = 'ALTA'` o inferior
- **THEN** el chip SHALL mostrarse estático sin animación

### Requirement: Transición de ruta en el catálogo público
La navegación entre secciones del catálogo público (`/plazas/alquiler`, `/plazas/comprar`, `/aparcar-ahora`) SHALL animarse con un fade de salida + fade de entrada usando `@angular/animations`. La duración SHALL ser `150ms` para salida y `200ms` para entrada.

#### Scenario: Navegación entre alquiler y comprar
- **WHEN** el usuario hace clic en "Comprar" en la navegación del catálogo
- **THEN** el contenido actual SHALL hacer fade-out en 150ms y el nuevo contenido SHALL hacer fade-in en 200ms

### Requirement: Sidenav con barra animada en ítem activo
El ítem activo del sidenav SHALL mostrar una barra vertical de 3px (`--ph-primary`) en el lado izquierdo implementada con `::after` pseudo-elemento. Al cambiar de sección, la barra SHALL aparecer en la nueva ruta activa con `transform: scaleY(0) → scaleY(1)` en `150ms`.

#### Scenario: Barra activa al navegar entre secciones
- **WHEN** el usuario navega a una nueva sección del portal
- **THEN** el nuevo ítem activo SHALL mostrar la barra lateral con animación scale en 150ms
