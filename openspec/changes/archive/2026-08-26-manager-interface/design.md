# Design: manager-interface

## Context

El gestor es el rol más operativo del sistema: abre/cierra turnos, cobra en garita, gestiona plazas delegadas y aprueba solicitudes de alquiler. Todo el backend necesario está implementado desde los changes 9 (gestor-shifts) y 10 (payment-control). Los portales de propietario (change 14) e inquilino (change 15) sirven de referencia directa para la arquitectura Angular.

Estado actual: `gestor-shell.ts` existe pero solo tiene `<router-outlet />`. `gestor.routes.ts` está vacío.

## Goals / Non-Goals

**Goals:**
- Portal Angular completo para el rol GESTOR con todas las secciones operativas.
- Reutilizar los servicios Angular existentes donde sea posible (`PagosService`, `ComunidadService`, `IncidenciasPortalService`).
- Shell responsive con `MatSidenav` (side en desktop, over en móvil) — mismo patrón que propietario e inquilino.
- Placeholder de sección Flex condicionado al módulo `FLEX` activo.

**Non-Goals:**
- Nuevos endpoints de backend (todo está disponible).
- Gestión de configuración de turnos (es función del admin, no del gestor).
- Implementación real de Flex (solo placeholder con `FeatureService.isActive('FLEX')`).
- Tests de integración en este change (se añadirán en el siguiente change o al archivar).

## Decisions

### 1. Servicios: reutilizar propietario + crear GestorService propio
**Decisión**: crear `gestor/services/gestor.service.ts` para turnos y plazas delegadas. Reutilizar directamente `PagosService`, `ComunidadService` e `IncidenciasPortalService` desde `propietario/services/`.

**Rationale**: Los servicios de comunidad, pagos e incidencias son idénticos para todos los roles autenticados — los endpoints ya aplican filtrado por rol en el backend. `GestorService` encapsula la lógica específica del gestor (turnos, `delegada_a_gestor`).

### 2. Turno activo: estado reactivo en el shell
**Decisión**: el `GestorShellComponent` carga el turno activo al iniciar (con `catchError` si no hay ninguno) y expone `turnoActivo = signal<Turno | null>(null)`. Las secciones hijas leen este estado a través del servicio.

**Rationale**: el turno activo condiciona la navegación (si no hay turno abierto, el dashboard lo muestra prominentemente). Mantenerlo en el shell evita que cada sección lo recargue por separado.

### 3. Cuadre de caja: formulario inline en la vista de turno
**Decisión**: la pantalla de turno activo muestra el formulario de cierre (`EfectivoCobrado`, `EfectivoEntregadoPropietarios`) con cálculo en tiempo real del saldo en caja. El cierre requiere confirmación con `MatDialog`.

**Rationale**: la operación de cierre es irreversible — el dialog de confirmación previene cierres accidentales, igual que en el portal propietario para acciones destructivas.

### 4. Cobros en garita: misma pantalla que pagos pendientes
**Decisión**: la sección "Cobros" muestra todos los pagos pendientes de plazas delegadas al gestor. Desde ahí se puede registrar el cobro en efectivo (estado `EN_GARITA`) o confirmar Bizum (`NOTIFICADO_POR_INQUILINO → CONFIRMADO`). El mismo componente sirve para ambas acciones.

**Rationale**: en garita, el gestor necesita ver todo de un vistazo sin navegar entre subpáginas. Un único componente con acciones inline es más eficiente operativamente.

### 5. Routing lazy-loaded igual que propietario e inquilino
**Decisión**: todas las rutas del gestor son lazy-loaded con `loadComponent`. La ruta raíz `''` redirige a `dashboard`.

```
/gestor/dashboard
/gestor/turno
/gestor/turnos          (historial)
/gestor/plazas          (delegadas)
/gestor/cobros
/gestor/solicitudes
/gestor/incidencias
/gestor/comunicados
```

## Risks / Trade-offs

- **[Riesgo: turno activo de otro gestor]** → El backend ya filtra: solo el gestor propietario del turno puede cerrarlo. La UI mostrará el turno activo aunque lo haya abierto otro gestor (si fuera el caso), pero el botón de cierre solo aparece si el `GestorId` coincide con el usuario actual.
- **[Riesgo: plazas sin contrato activo]** → Una plaza delegada puede estar disponible (sin inquilino). La UI maneja el caso null del contrato mostrando "Sin inquilino activo".
- **[Riesgo: Vite cache tras crear nuevos componentes]** → Al igual que en cambios anteriores, si `ng serve` estaba corriendo antes de crear los ficheros, se debe reiniciar con `rm -rf .angular/cache`.

## Migration Plan

1. Reescribir `gestor-shell.ts` con sidenav completo.
2. Rellenar `gestor.routes.ts` con todas las rutas lazy.
3. Crear `gestor/services/gestor.service.ts`.
4. Crear componentes de sección uno a uno.
5. Verificar en browser con dev-up levantado (login como `superadmin@parkinghub.com` → no tiene acceso a /gestor; usar credenciales del gestor seed si existen, o crear uno desde Swagger).
