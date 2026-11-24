## 1. Tokens de movimiento y elevación

- [x] 1.1 Añadir tokens de movimiento a `styles.scss`: `--ph-duration-fast`, `--ph-duration`, `--ph-duration-slow`, `--ph-easing-out`, `--ph-easing-in`, `--ph-easing-standard`, `--ph-transition-fast`, `--ph-transition`, `--ph-transition-slow`
- [x] 1.2 Añadir token `--ph-shadow-hover: 0 12px 32px rgba(30,95,173,0.18)` y `--ph-radius-xl: 24px` a `styles.scss`
- [x] 1.3 Añadir `--ph-space-10: 40px` a la escala de espaciado en `styles.scss`
- [x] 1.4 Actualizar el override global de `mat-mdc-card` en `styles.scss` para usar `transition: transform var(--ph-transition), box-shadow var(--ph-transition)` en lugar del valor hardcodeado

## 2. SkeletonCardComponent y animaciones de entrada

- [x] 2.1 Crear `plazahub-web/src/app/shared/skeleton-card.component.ts`: standalone component con `@Input() count = 6`, grid de N rectángulos con animación shimmer (`@keyframes shimmer`, `background: linear-gradient(90deg, ...)`, `background-size: 200%`, `animation: 1.5s infinite`)
- [x] 2.2 Añadir la clase utilitaria `.ph-card-interactive` en `styles.scss`: `cursor: pointer`, `transition: transform var(--ph-transition), box-shadow var(--ph-transition)`, hover con `translateY(-2px)` y `--ph-shadow-lg`
- [x] 2.3 Añadir `@keyframes ph-fade-slide-in` en `styles.scss` y la clase `.ph-list-animated > *` con `animation: ph-fade-slide-in var(--ph-transition-slow) var(--ph-easing-out) both`
- [x] 2.4 Exportar `SkeletonCardComponent` desde `plazahub-web/src/app/shared/index.ts` (o crearlo si no existe)

## 3. Catálogo público — hover enriquecido y hero animado

- [x] 3.1 Actualizar `alquiler-listado.component.ts`: reemplazar el spinner de carga por `<app-skeleton-card [count]="6" />`, añadir clase `ph-list-animated` al grid de tarjetas y binding de `animation-delay` por índice (`[style.animation-delay]="'calc(min(' + i + ' * 60ms, 300ms))'"`
- [x] 3.2 Actualizar `alquiler-listado.component.ts`: añadir sección hero con `h1` prominente, subtítulo y fondo gradiente `--ph-primary-50 → --ph-white`; animar entrada del hero con `@keyframes ph-fade-slide-in` a 400ms
- [x] 3.3 Actualizar estilos de la tarjeta de alquiler: añadir `overflow: hidden` al contenedor de imagen, `transition: transform 300ms var(--ph-easing-out)` al `img`, y en hover `transform: scale(1.04)`; añadir clase `.ph-card-interactive` a la tarjeta entera
- [x] 3.4 Actualizar `comprar-listado.component.ts`: mismas mejoras que alquiler (skeleton, lista animada, hover de imagen en tarjeta de compra)

## 4. Header y footer públicos

- [x] 4.1 Actualizar `public-header.component.ts`: añadir `@HostListener('window:scroll')` que aplique/retire clase `scrolled` al superar 10px; añadir estilos para `.scrolled` con `box-shadow: var(--ph-shadow-sm)` y `transition: box-shadow var(--ph-transition)`
- [x] 4.2 Actualizar estilos de los enlaces de navegación del header: añadir `transition: color var(--ph-transition-fast)` en reposo y `color: var(--ph-primary)` en hover/activo

## 5. Sidenav con barra animada en ítem activo

- [x] 5.1 Actualizar los estilos de `.nav-active` en los shell components de los portales (admin, gestor, vigilante, propietario, inquilino, superadmin) para añadir `position: relative` y un pseudo-elemento `::after` con `position: absolute; left: 0; top: 50%; transform: translateY(-50%) scaleY(0); width: 3px; height: 70%; background: var(--ph-primary); transition: transform var(--ph-transition-fast) var(--ph-easing-out)`
- [x] 5.2 Añadir la regla `a.nav-active::after { transform: translateY(-50%) scaleY(1); }` para activar la barra cuando el ítem está activo

## 6. Chip de urgencia URGENTE con pulso

- [x] 6.1 Añadir `@keyframes ph-pulse` en `styles.scss`: `0%, 100% { box-shadow: 0 0 0 0 rgba(220,38,38,0.4) } 50% { box-shadow: 0 0 0 6px rgba(220,38,38,0) }`
- [x] 6.2 Actualizar los listados de incidencias en admin (`incidencias.component.ts`), gestor y vigilante para añadir la clase `urgente-pulse` al chip cuando `urgencia === 'URGENTE'`; añadir estilo `.urgente-pulse { animation: ph-pulse 1.5s infinite; }`

## 7. Transiciones de ruta en el catálogo público

- [x] 7.1 Añadir `BrowserAnimationsModule` (o `provideAnimations()`) a `app.config.ts` si no está ya incluido
- [x] 7.2 Crear la animación de ruta `routeTransitions` en `plazahub-web/src/app/shared/route-animations.ts` con `trigger('routeAnim', [ transition('* <=> *', [ ... fade out 150ms + fade in 200ms ... ]) ])`
- [x] 7.3 Aplicar `[@routeAnim]="outlet.isActivated ? outlet.activatedRoute : ''"` al `<router-outlet>` del `PublicShellComponent`

## 8. Hover en tarjetas de los portales autenticados

- [x] 8.1 Añadir clase `ph-card-interactive` a las tarjetas de incidencias en portales admin, gestor, vigilante, propietario e inquilino
- [x] 8.2 Añadir clase `ph-card-interactive` a las tarjetas de pagos en portales propietario e inquilino
- [x] 8.3 Añadir clase `ph-card-interactive` a las tarjetas de comunicados en portales propietario e inquilino
- [x] 8.4 Añadir clase `ph-list-animated` a los contenedores de listas principales en portales admin, gestor, propietario e inquilino
- [x] 8.5 Reemplazar los spinners de carga principales por `<app-skeleton-card>` en los listados de incidencias y pagos de los portales

## 9. Verificación

- [x] 9.1 Verificar en browser: hover en tarjetas del catálogo de alquiler eleva la tarjeta y hace zoom en la imagen
- [x] 9.2 Verificar en browser: animación de entrada secuencial visible al cargar el catálogo
- [x] 9.3 Verificar en browser: skeletons aparecen al cargar y se reemplazan por tarjetas reales
- [x] 9.4 Verificar en browser: hero del catálogo tiene animación de entrada y fondo gradiente
- [x] 9.5 Verificar en browser: header del catálogo añade sombra al hacer scroll
- [x] 9.6 Verificar en browser: sidenav muestra barra animada en el ítem activo al navegar entre secciones
- [x] 9.7 Verificar en browser: chip URGENTE en incidencias muestra pulso animado
- [x] 9.8 Verificar en browser: transición de ruta (fade) al navegar entre secciones del catálogo
- [x] 9.9 Compilación TypeScript sin errores: `ng build` pasa limpio
