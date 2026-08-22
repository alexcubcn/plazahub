## Why

La aplicación usa Angular Material con todos sus valores por defecto. Antes de construir los portales (changes #15–#19) necesitamos establecer una identidad visual consistente que guíe cada pantalla. La referencia es JustPark.com: limpia, orientada a la confianza, con jerarquía clara y mucho espacio en blanco — adaptada al contexto español y a comunidades de propietarios.

## What Changes

- Tema Angular Material personalizado: paleta de colores, tipografía y elevaciones propias de PlazaHub
- Variables CSS globales (tokens de diseño) para colores, espaciado y radios de borde
- Estilos globales base: reset, tipografía, layout helpers
- Componentes compartidos Angular reutilizables: `ParkingCardComponent`, `StatusBadgeComponent`, `EmptyStateComponent`, `ConfirmDialogComponent`, `PageHeaderComponent`
- Catálogo público (`/plazas/alquiler` y `/plazas/comprar`) actualizado con el nuevo sistema visual
- Guía de estilo documentada en `plazahub-web/STYLEGUIDE.md` como referencia para futuros changes

## Capabilities

### New Capabilities

- `design-tokens`: Paleta de colores, escala tipográfica, espaciado y radios de borde definidos como variables CSS y tema Angular Material
- `shared-components`: Biblioteca de componentes Angular reutilizables que implementan el sistema visual

### Modified Capabilities

- `angular-shell`: Actualización del shell público (header, footer, layout) con el nuevo sistema visual

## Impact

- `plazahub-web/src/styles.scss` — estilos globales y tokens CSS
- `plazahub-web/src/theme.scss` — tema Angular Material personalizado
- `plazahub-web/src/app/shared/` — nuevos componentes compartidos
- `plazahub-web/src/app/public/` — catálogo actualizado con nuevos estilos
- Sin cambios en backend ni base de datos
