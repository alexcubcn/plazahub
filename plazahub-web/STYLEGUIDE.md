# PlazaHub — Style Guide

Referencia visual para todos los changes de portales. Inspirado en JustPark.com: limpio, confiable, mucho espacio en blanco.

---

## Colores

### Primario — Azul confianza

| Token | Valor | Uso |
|---|---|---|
| `--ph-primary-900` | `#0D2137` | Texto sobre fondo primario oscuro |
| `--ph-primary-700` | `#1B3F6B` | Variante oscura |
| `--ph-primary` | `#1E5FAD` | Botones primarios, enlaces activos, brand |
| `--ph-primary-400` | `#4A84C8` | Iconos, elementos secundarios |
| `--ph-primary-100` | `#D6E4F7` | Fondos activos ligeros |
| `--ph-primary-50` | `#EEF5FD` | Hover de navegación |

### Acento — Verde éxito / disponible

| Token | Valor | Uso |
|---|---|---|
| `--ph-accent` | `#00A878` | Disponible, confirmado, precio en venta |
| `--ph-accent-light` | `#D4F4EB` | Fondo de badges disponible |

### Neutros

| Token | Valor | Uso |
|---|---|---|
| `--ph-gray-900` | `#1A1A2E` | Texto principal, fondo footer |
| `--ph-gray-700` | `#3D3D5C` | Texto secundario |
| `--ph-gray-500` | `#6B6B8A` | Placeholder, texto deshabilitado |
| `--ph-gray-300` | `#C8C8D8` | Bordes, dividers |
| `--ph-gray-100` | `#F4F4F8` | Fondos de sección, foto placeholder |
| `--ph-white` | `#FFFFFF` | Fondo principal |

### Estados de plaza

| Token | Color | Estado |
|---|---|---|
| `--ph-estado-disponible` | `#00A878` | DISPONIBLE |
| `--ph-estado-alquilada` | `#3B82F6` | ALQUILADA |
| `--ph-estado-en-venta` | `#F59E0B` | EN_VENTA |
| `--ph-estado-mantenimiento` | `#6B6B8A` | MANTENIMIENTO |
| `--ph-estado-uso-propio` | `#8B5CF6` | USO_PROPIO |
| `--ph-estado-ocupada-flex` | `#EF4444` | OCUPADA_FLEX |

---

## Tipografía

- **Fuente**: Inter (Google Fonts) → Roboto → sans-serif
- **Suavizado**: `-webkit-font-smoothing: antialiased`

| Clase/Elemento | Tamaño | Peso | Uso |
|---|---|---|---|
| `h1` | 28px | 700 | Título de página |
| `h2` | 22px | 600 | Sección principal |
| `h3` | 18px | 600 | Título de tarjeta |
| `body` | 15px | 400 | Texto corriente |
| `.text-sm` | 13px | 400 | Metadatos, planta, dimensiones |
| `.text-label` | 11px | 600 uppercase | Etiquetas de campo |

---

## Espaciado

Base 4px. Usar siempre tokens, nunca valores arbitrarios.

| Token | Valor |
|---|---|
| `--ph-space-1` | 4px |
| `--ph-space-2` | 8px |
| `--ph-space-3` | 12px |
| `--ph-space-4` | 16px |
| `--ph-space-6` | 24px |
| `--ph-space-8` | 32px |
| `--ph-space-12` | 48px |
| `--ph-space-16` | 64px |

**Layout**: `--ph-max-width: 1200px`. Usar clase `.ph-container` para centrar contenido con padding lateral.

---

## Forma

| Token | Valor | Uso |
|---|---|---|
| `--ph-radius-sm` | 6px | Badges, chips |
| `--ph-radius` | 10px | Cards, inputs |
| `--ph-radius-lg` | 16px | Modales, drawers |

---

## Sombras

| Token | Valor | Uso |
|---|---|---|
| `--ph-shadow-sm` | `0 1px 3px rgba(0,0,0,0.08)` | Header en scroll |
| `--ph-shadow` | `0 2px 8px rgba(0,0,0,0.10)` | Cards en reposo |
| `--ph-shadow-lg` | `0 8px 24px rgba(0,0,0,0.12)` | Cards en hover, modales |

**Transición estándar**: `var(--ph-transition)` = `200ms ease`

---

## Componentes compartidos

### `<app-status-badge estado="DISPONIBLE" />`
Chip con color semántico por estado de plaza. Estados soportados: `DISPONIBLE`, `ALQUILADA`, `EN_VENTA`, `USO_PROPIO`, `OCUPADA_FLEX`, `MANTENIMIENTO`.

### `<app-empty-state icon="inbox" title="..." message="..." />`
Estado vacío centrado. Prop opcional `actionLabel` + evento `(action)` para CTA.

### `<app-page-header title="Mis plazas" subtitle="..." />`
Cabecera de sección con `ng-content` para botones de acción a la derecha.
```html
<app-page-header title="Mis plazas">
  <button mat-flat-button>Añadir plaza</button>
</app-page-header>
```

### `ConfirmDialogComponent`
Abre mediante `MatDialog`:
```typescript
const ref = this.dialog.open(ConfirmDialogComponent, {
  data: { title: 'Eliminar', message: '¿Seguro?', confirmLabel: 'Eliminar', cancelLabel: 'Cancelar' }
});
ref.afterClosed().subscribe(confirmed => { if (confirmed) { ... } });
```

---

## Referencia visual

**JustPark.com** es la referencia principal: interfaz limpia, fondo blanco dominante, jerarquía tipográfica clara, cards con sombra sutil y hover con elevación, navegación sin decoración excesiva. Se adapta al contexto de plazas de parking en España.
