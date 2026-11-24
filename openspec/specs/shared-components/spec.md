# Spec: shared-components

## Purpose

Biblioteca de componentes Angular reutilizables que implementan el sistema visual de PlazaHub. Estos componentes se usan en todos los portales para garantizar consistencia visual sin duplicar código.

---

## Requirements

### Requirement: StatusBadgeComponent muestra el estado de una plaza con color semántico
`StatusBadgeComponent` (`app/shared/status-badge.component.ts`) SHALL aceptar un `@Input() estado: string` y renderizar un chip con el color correspondiente al token CSS de estado de plaza. Los estados soportados son: `DISPONIBLE`, `ALQUILADA`, `EN_VENTA`, `USO_PROPIO`, `OCUPADA_FLEX`, `MANTENIMIENTO`. El label SHALL mostrarse en español con `TitleCasePipe`. Si el estado no se reconoce, SHALL mostrar un chip neutro con el valor tal cual.

#### Scenario: Plaza disponible
- **WHEN** se renderiza `<app-status-badge estado="DISPONIBLE" />`
- **THEN** SHALL mostrar un chip verde con texto "Disponible" usando `--ph-estado-disponible`.

#### Scenario: Estado desconocido
- **WHEN** se renderiza `<app-status-badge estado="RESERVADA" />`
- **THEN** SHALL mostrar un chip gris con el texto "Reservada".

### Requirement: EmptyStateComponent muestra pantallas vacías consistentes
`EmptyStateComponent` (`app/shared/empty-state.component.ts`) SHALL aceptar `@Input() icon: string`, `@Input() title: string` y `@Input() message: string`. Renderizará un estado vacío centrado con icono Material, título y mensaje. Opcionalmente acceptará un `@Input() actionLabel: string` y `@Output() action` para mostrar un botón CTA.

#### Scenario: Listado sin plazas disponibles
- **WHEN** la API devuelve un array vacío en `/plazas/alquiler`
- **THEN** el componente SHALL renderizar el icono, título "No hay plazas disponibles" y el mensaje descriptivo centrado en la página.

#### Scenario: Estado vacío con acción
- **WHEN** `actionLabel` está definido
- **THEN** SHALL mostrar un botón `mat-flat-button` debajo del mensaje que emite `action` al hacer clic.

### Requirement: PageHeaderComponent define la cabecera de sección de los portales
`PageHeaderComponent` (`app/shared/page-header.component.ts`) SHALL aceptar `@Input() title: string`, `@Input() subtitle?: string` y un slot `ng-content` para acciones (botones). Renderizará una cabecera de sección con separador visual inferior consistente con el sistema de espaciado.

#### Scenario: Cabecera con título y botón de acción
- **WHEN** se usa `<app-page-header title="Mis plazas"><button mat-flat-button>Añadir plaza</button></app-page-header>`
- **THEN** SHALL mostrar el título a la izquierda y el botón proyectado a la derecha, alineados verticalmente.

### Requirement: ConfirmDialogComponent centraliza los diálogos de confirmación
`ConfirmDialogComponent` (`app/shared/confirm-dialog.component.ts`) SHALL implementarse como un `MatDialog` reutilizable. Se invocará via `MatDialog.open(ConfirmDialogComponent, { data: { title, message, confirmLabel?, cancelLabel? } })`. El resultado SHALL ser `true` si el usuario confirma o `false`/`undefined` si cancela.

#### Scenario: Usuario confirma una acción destructiva
- **WHEN** se abre `ConfirmDialogComponent` con `{ title: "Eliminar plaza", message: "Esta acción no se puede deshacer." }`
- **THEN** SHALL mostrar el diálogo con botón "Cancelar" (neutro) y "Confirmar" (color warn), y emitir `true` al confirmar.

### Requirement: Actualización visual del header y footer públicos
El `PublicHeaderComponent` y `PublicFooterComponent` existentes SHALL actualizarse para usar los tokens de diseño: colores `--ph-primary-*`, tipografía, espaciado y sombra. El header SHALL tener fondo blanco con `--ph-shadow-sm` al hacer scroll (clase `scrolled` vía `HostListener`). El logo SHALL ser el nombre "PlazaHub" en `--ph-primary` con peso 700. Los enlaces de navegación SHALL usar `--ph-gray-700` en reposo y `--ph-primary` en hover/activo.

#### Scenario: Header con sombra al hacer scroll
- **WHEN** el usuario hace scroll hacia abajo más de 10px
- **THEN** el header SHALL añadir la clase `scrolled` que aplica `box-shadow: var(--ph-shadow-sm)` con transición suave de 200ms.

#### Scenario: Enlace activo en navegación
- **WHEN** el usuario está en `/plazas/alquiler`
- **THEN** el enlace "Alquiler" SHALL mostrar el color `--ph-primary` y un subrayado de 2px como indicador visual de ruta activa (`routerLinkActive`).

### Requirement: Actualización visual de las tarjetas del catálogo público
`SpotCardAlquilerComponent` y `SpotCardComprarComponent` SHALL actualizarse para usar los tokens de diseño: radio `--ph-radius`, sombra `--ph-shadow`, espaciado `--ph-space-*`. Las tarjetas SHALL tener hover con `transform: translateY(-3px)` y `box-shadow: var(--ph-shadow-hover)` con `transition: transform 300ms var(--ph-easing-out)`.

#### Scenario: Tarjeta con hover elevado
- **WHEN** el cursor pasa sobre una tarjeta de plaza del catálogo
- **THEN** SHALL aplicar `transform: translateY(-3px)` y `--ph-shadow-hover` en `200ms var(--ph-easing-out)`

### Requirement: SkeletonCardComponent para estados de carga
`SkeletonCardComponent` (`app/shared/skeleton-card.component.ts`) SHALL ser un standalone component que muestre el esqueleto animado de una tarjeta de contenido. SHALL aceptar `@Input() count: number = 6` para renderizar N skeletons en un grid. El shimmer SHALL implementarse con `@keyframes shimmer` usando `background: linear-gradient(90deg, --ph-gray-100, --ph-gray-300, --ph-gray-100)` y `background-size: 200%`. Los skeletons SHALL tener una altura mínima de `280px` para coincidir con las cards del catálogo.

#### Scenario: Lista cargando muestra skeletons
- **WHEN** `cargando()` es `true` en un listado de tarjetas
- **THEN** SHALL mostrar 6 rectangulares animados con el efecto shimmer

#### Scenario: Dimensiones consistentes con las tarjetas reales
- **WHEN** los skeletons se renderizan en el grid del catálogo
- **THEN** SHALL ocupar el mismo espacio visual que las tarjetas reales, evitando salto de layout al cargar

### Requirement: Clase utilitaria `.ph-card-interactive` para hover en tarjetas de portales
Los estilos globales SHALL definir una clase `.ph-card-interactive` que implemente el hover estándar de tarjeta: `cursor: pointer`, `transition: transform var(--ph-transition), box-shadow var(--ph-transition)` y en hover `transform: translateY(-2px)`, `box-shadow: var(--ph-shadow-lg)`. Esta clase SHALL aplicarse a las tarjetas de incidencias, pagos, contratos y comunicados en todos los portales.

#### Scenario: Tarjeta de incidencia con hover
- **WHEN** el cursor entra sobre una tarjeta de incidencia en el portal Admin
- **THEN** la tarjeta SHALL elevarse 2px con la sombra aumentada en 200ms

### Requirement: Clase utilitaria `.ph-list-animated` para animaciones de entrada en listas
Los estilos globales SHALL definir un `@keyframes` `ph-fade-slide-in` y la clase `.ph-list-animated > *` que aplique la animación con `animation-fill-mode: both`. El stagger SHALL calcularse por binding en el template: `[style.animation-delay]="'calc(' + i + ' * 60ms)'"` con un cap de `300ms` usando `min()` CSS.

#### Scenario: Ítems de lista entran con animación secuencial
- **WHEN** una lista con clase `ph-list-animated` termina de renderizarse
- **THEN** cada hijo SHALL aparecer con fade-in + slide-up con un retraso de 60ms por ítem
