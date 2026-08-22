## 1. Fuente e índice HTML

- [x] 1.1 Añadir `<link rel="preconnect">` a Google Fonts y `<link>` de Inter (pesos 400, 600, 700) en `plazahub-web/index.html`

## 2. Tokens CSS y tema Angular Material

- [x] 2.1 Crear `plazahub-web/src/theme.scss` con el tema Angular Material 3 usando `mat.define-theme` con primary `#1E5FAD` y tertiary `#00A878`
- [x] 2.2 Reescribir `plazahub-web/src/styles.scss`: importar theme.scss, definir todas las custom properties `--ph-*` (colores, espaciado, radios, sombras), reset base (`box-sizing`, `margin: 0`), helpers tipográficos (`h1`–`h3`, `body`, `.text-sm`, `.text-label`) y clase `.ph-container` con `max-width: var(--ph-max-width)` centrada

## 3. Componentes compartidos

- [x] 3.1 Crear `plazahub-web/src/app/shared/status-badge.component.ts`: standalone, `@Input() estado: string`, chip con color semántico por token CSS de estado de plaza, label en español
- [x] 3.2 Crear `plazahub-web/src/app/shared/empty-state.component.ts`: standalone, `@Input() icon`, `title`, `message`, `@Input() actionLabel?`, `@Output() action`
- [x] 3.3 Crear `plazahub-web/src/app/shared/page-header.component.ts`: standalone, `@Input() title`, `@Input() subtitle?`, `ng-content` para acciones
- [x] 3.4 Crear `plazahub-web/src/app/shared/confirm-dialog.component.ts`: standalone, `MAT_DIALOG_DATA` con `{ title, message, confirmLabel?, cancelLabel? }`, devuelve `true`/`false`

## 4. Actualización del shell público

- [x] 4.1 Actualizar `PublicHeaderComponent`: fondo blanco, sombra `--ph-shadow-sm` al scroll via `HostListener`, logo "PlazaHub" en `--ph-primary` peso 700, enlaces con color `--ph-gray-700` en reposo y `--ph-primary` en hover/activo, `routerLinkActive`
- [x] 4.2 Actualizar `PublicFooterComponent`: fondo `--ph-gray-900`, texto `--ph-gray-300`, layout centrado con `.ph-container`

## 5. Actualización de tarjetas del catálogo

- [x] 5.1 Actualizar `SpotCardAlquilerComponent`: usar `--ph-radius`, `--ph-shadow`, `--ph-space-*`, hover con `translateY(-2px)` y `--ph-shadow-lg`; reemplazar `StatusBadgeComponent` actual si hay uno ad-hoc por el nuevo shared
- [x] 5.2 Actualizar `SpotCardComprarComponent`: mismos tokens que alquiler, badge de precio con `--ph-accent` o "Consultar precio" en `--ph-gray-500`
- [x] 5.3 Actualizar `AlquilerListadoComponent` y `ComprarListadoComponent`: usar `EmptyStateComponent` en lugar del `<p class="empty-msg">` actual; usar `PageHeaderComponent` para el título de sección

## 6. Verificación visual

- [x] 6.1 Verificar en el navegador que `http://localhost:4200/plazas/alquiler` muestra el nuevo tema: colores PlazaHub, Inter como fuente, tarjetas con hover elevado, header con sombra al scroll
- [x] 6.2 Verificar que `http://localhost:4200/plazas/comprar` aplica los mismos estilos

## 7. Guía de estilo

- [x] 7.1 Crear `plazahub-web/STYLEGUIDE.md` documentando: paleta de colores con valores hex, escala tipográfica, tokens de espaciado, componentes shared disponibles con ejemplo de uso, y la referencia visual JustPark
