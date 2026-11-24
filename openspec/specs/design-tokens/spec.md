# Spec: design-tokens

## Purpose

Establece los tokens de diseño de PlazaHub: paleta de colores, escala tipográfica, espaciado, radios de borde y elevaciones. Inspira en el estilo de JustPark — limpio, confiable, mucho espacio en blanco — adaptado al contexto de comunidades de propietarios en España.

---

## Requirements

### Requirement: Paleta de colores como variables CSS globales
El sistema SHALL definir una paleta de colores en `styles.scss` como custom properties CSS (`--ph-*`) disponibles en toda la aplicación. La paleta SHALL incluir:

**Primario** (azul confianza):
- `--ph-primary-900: #0D2137`
- `--ph-primary-700: #1B3F6B`
- `--ph-primary: #1E5FAD` (base, botones primarios, enlaces activos)
- `--ph-primary-400: #4A84C8`
- `--ph-primary-100: #D6E4F7`
- `--ph-primary-50: #EEF5FD`

**Acento** (verde éxito / disponible):
- `--ph-accent: #00A878` (disponible, confirmado, CTA secundario)
- `--ph-accent-light: #D4F4EB`

**Neutros**:
- `--ph-gray-900: #1A1A2E` (texto principal)
- `--ph-gray-700: #3D3D5C` (texto secundario)
- `--ph-gray-500: #6B6B8A` (texto deshabilitado, placeholder)
- `--ph-gray-300: #C8C8D8` (bordes, dividers)
- `--ph-gray-100: #F4F4F8` (fondos de sección, cards)
- `--ph-white: #FFFFFF`

**Estados**:
- `--ph-success: #00A878`
- `--ph-warning: #F59E0B`
- `--ph-error: #DC2626`
- `--ph-info: #3B82F6`

**Estado de plazas**:
- `--ph-estado-disponible: #00A878`
- `--ph-estado-alquilada: #3B82F6`
- `--ph-estado-en-venta: #F59E0B`
- `--ph-estado-mantenimiento: #6B6B8A`
- `--ph-estado-uso-propio: #8B5CF6`
- `--ph-estado-ocupada-flex: #EF4444`

#### Scenario: Variables CSS accesibles en componentes
- **WHEN** cualquier componente Angular usa `var(--ph-primary)` en sus estilos
- **THEN** el navegador SHALL resolver el color `#1E5FAD` correctamente en todos los portales.

### Requirement: Tema Angular Material personalizado
`theme.scss` SHALL definir un tema Angular Material 3 usando la paleta de PlazaHub. El tema SHALL configurar:
- `primary`: basado en `#1E5FAD`
- `tertiary`: basado en `#00A878`
- Tipografía: Roboto (ya incluida por Material) con ajuste de pesos

El tema SHALL ser importado en `styles.scss` como punto de entrada único.

#### Scenario: Botón primary usa color corporativo
- **WHEN** se renderiza `<button mat-flat-button color="primary">Reservar</button>`
- **THEN** el botón SHALL mostrar el color `--ph-primary` como fondo, no el índigo por defecto de Material.

### Requirement: Escala tipográfica
Los estilos globales SHALL definir la siguiente jerarquía tipográfica:

- `h1`: 28px / 700 / line-height 1.2 / color `--ph-gray-900`
- `h2`: 22px / 600 / line-height 1.3 / color `--ph-gray-900`
- `h3`: 18px / 600 / line-height 1.4 / color `--ph-gray-900`
- `body` (base): 15px / 400 / line-height 1.6 / color `--ph-gray-700`
- `.text-sm`: 13px / 400 / color `--ph-gray-500`
- `.text-label`: 11px / 600 / uppercase / letter-spacing 0.08em / color `--ph-gray-500`

Fuente: `'Inter', 'Roboto', sans-serif`. Inter se SHALL cargar desde Google Fonts.

#### Scenario: Jerarquía visual en la página de listado
- **WHEN** el usuario abre `/plazas/alquiler`
- **THEN** el título `h1` SHALL tener mayor peso visual que los subtítulos de tarjeta `h3`, con la escala definida.

### Requirement: Tokens de espaciado y layout
Los estilos globales SHALL definir una escala de espaciado basada en múltiplos de 4px:
- `--ph-space-1: 4px`
- `--ph-space-2: 8px`
- `--ph-space-3: 12px`
- `--ph-space-4: 16px`
- `--ph-space-6: 24px`
- `--ph-space-8: 32px`
- `--ph-space-10: 40px`
- `--ph-space-12: 48px`
- `--ph-space-16: 64px`

Anchura máxima del contenido: `--ph-max-width: 1200px`. El contenedor SHALL centrarse con `margin: 0 auto` y `padding: 0 var(--ph-space-4)`.

#### Scenario: Contenedor centrado en pantalla ancha
- **WHEN** el viewport supera 1200px de anchura
- **THEN** el contenido SHALL quedar centrado con máximo `1200px` y espaciado lateral de `16px`.

### Requirement: Tokens de forma y elevación
Los estilos globales SHALL definir:

Radios de borde:
- `--ph-radius-sm: 6px` (badges, chips)
- `--ph-radius: 10px` (cards, inputs)
- `--ph-radius-lg: 16px` (modales, paneles)
- `--ph-radius-xl: 24px` (cards destacadas del catálogo)

Sombras:
- `--ph-shadow-sm: 0 1px 3px rgba(0,0,0,0.08)` (hover sutil, header con scroll)
- `--ph-shadow: 0 2px 8px rgba(0,0,0,0.10)` (cards en reposo)
- `--ph-shadow-lg: 0 8px 24px rgba(0,0,0,0.14)` (cards en hover, modales, drawers)
- `--ph-shadow-hover: 0 12px 32px rgba(30,95,173,0.18)` (hover en cards del catálogo público — sombra con tinte primario)

#### Scenario: Cards con elevación consistente
- **WHEN** se renderiza cualquier `mat-card` de la aplicación
- **THEN** SHALL usar `--ph-shadow` en reposo y `--ph-shadow-lg` en hover, con transición de 200ms.

### Requirement: Tokens de movimiento
Los estilos globales SHALL definir tokens CSS para animaciones y transiciones:

Duraciones:
- `--ph-duration-fast: 150ms`
- `--ph-duration: 200ms`
- `--ph-duration-slow: 350ms`

Funciones de easing:
- `--ph-easing-out: cubic-bezier(0.0, 0.0, 0.2, 1)` (elementos que entran o se elevan)
- `--ph-easing-in: cubic-bezier(0.4, 0.0, 1, 1)` (elementos que salen)
- `--ph-easing-standard: cubic-bezier(0.4, 0.0, 0.2, 1)` (movimientos de posición)

Tokens compuestos:
- `--ph-transition-fast: var(--ph-duration-fast) var(--ph-easing-out)`
- `--ph-transition: var(--ph-duration) var(--ph-easing-out)`
- `--ph-transition-slow: var(--ph-duration-slow) var(--ph-easing-standard)`

#### Scenario: Token de transición usado en hover de card
- **WHEN** una card implementa `transition: transform var(--ph-transition), box-shadow var(--ph-transition)`
- **THEN** el hover SHALL completarse en exactamente 200ms con easing `cubic-bezier(0.0,0.0,0.2,1)`
