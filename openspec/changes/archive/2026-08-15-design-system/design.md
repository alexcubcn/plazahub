## Context

El frontend usa Angular Material 3 con valores por defecto (índigo/rosa). No hay tokens de diseño, estilos globales coherentes ni componentes compartidos más allá de los mínimos del catálogo público. La referencia visual acordada es JustPark.com: interfaz limpia, blanca, orientada a la confianza, jerarquía tipográfica clara y mucho espacio en blanco. Se adapta al contexto español y a comunidades de propietarios.

## Goals / Non-Goals

**Goals:**
- Establecer tokens CSS globales como fuente de verdad de color, tipografía y espaciado
- Configurar un tema Angular Material 3 con la paleta PlazaHub
- Crear los 4 componentes compartidos de mayor reuso (StatusBadge, EmptyState, PageHeader, ConfirmDialog)
- Actualizar el shell público (header, footer, tarjetas) con el nuevo sistema visual
- Que los changes de portales (#15-#19) puedan construirse directamente sobre estos tokens sin decisiones de diseño ad-hoc

**Non-Goals:**
- Diseño de pantallas de los portales (propietario, gestor, admin, superadmin) — eso pertenece a cada change de portal
- Animaciones complejas ni microinteracciones más allá de las de hover básicas
- Dark mode — se puede añadir como change independiente en el futuro
- Librería de iconos custom — se usa Material Icons incluido con Angular Material

## Decisions

### D1: Variables CSS custom properties como capa de tokens, no SCSS variables

Se usan `--ph-*` custom properties en lugar de variables SCSS (`$ph-*`). **Por qué**: las custom properties son accesibles en tiempo de ejecución (útil para futuros temas o modo oscuro), funcionan en estilos de componentes Angular (Emulated ViewEncapsulation) sin necesidad de importar archivos SCSS, y son estándar nativo. Alternativa descartada: tokens SCSS puro — no accesibles desde CSS de componentes sin importación explícita.

### D2: Angular Material 3 (M3) en lugar de M2

Angular Material 3 es el estándar actual de Angular Material con soporte a largo plazo. La API de theming M3 (`mat.define-theme`) es más limpia y usa `color-scheme` nativo. La paleta M3 acepta colores seed y genera automáticamente las variantes de tono necesarias, simplificando el `theme.scss`. Alternativa descartada: M2 — deprecado, más verboso y sin soporte futuro.

### D3: `theme.scss` separado importado en `styles.scss`

El tema Material se define en `theme.scss` y `styles.scss` importa primero las custom properties y luego el tema. **Por qué**: mantiene la separación entre tokens de diseño y configuración de Material, facilita sustituir el tema en el futuro sin tocar los tokens base.

### D4: Componentes compartidos en `app/shared/` como standalone

Todos los componentes shared son standalone (sin NgModule). Se importan directamente en los componentes que los necesitan. Consistente con el patrón ya establecido en el proyecto.

### D5: Fuente Inter desde Google Fonts

JustPark usa una sans-serif humanista cercana a Inter. Inter es la elección más próxima disponible en Google Fonts, con excelente legibilidad en pantalla y pesos 400/600/700 suficientes para la escala tipográfica. Roboto (incluida por Material) actúa como fallback.

## Risks / Trade-offs

- [Angular M3 theming API en versión estable] → Usar `@angular/material` última versión estable. Revisar notas de release si hay breaking changes en `mat.define-theme`.
- [Actualizar tarjetas del catálogo puede romper estilos existentes] → Los estilos actuales son mínimos y inline en los componentes. La actualización es sencilla y reversible.
- [Google Fonts requiere conexión externa en desarrollo] → Aceptable para desarrollo. En producción la carga es asíncrona y no bloquea el render.

## Migration Plan

1. Añadir `@import` de Inter en `index.html` (link preconnect + stylesheet)
2. Escribir `src/theme.scss` con el tema M3
3. Reescribir `src/styles.scss`: custom properties → include tema → reset base → helpers tipográficos
4. Crear los 4 componentes shared
5. Actualizar `PublicHeaderComponent`, `PublicFooterComponent`, `SpotCardAlquilerComponent`, `SpotCardComprarComponent`
6. Verificar en el navegador que el catálogo público se ve correctamente
7. Escribir `plazahub-web/STYLEGUIDE.md` con los tokens y ejemplos de uso

Sin cambios de rutas, modelos ni backend. Rollback: revertir `styles.scss` y `theme.scss` a sus versiones anteriores.
