## Context

El módulo `propietario` de Angular existe como stub (shell vacío, sin rutas hijas). El backend está 100% implementado. El portal propietario es el primero de los 5 portales que se construyen (changes #14-18) y establece el patrón arquitectónico que seguirán los demás.

Stack Angular: standalone components, Angular Material 3, `inject()`, `HttpClient` con interceptores de auth y base URL ya configurados. `FeatureService.isActive(modulo)` detecta módulos premium. `roleGuard` y `authGuard` ya existen.

## Goals / Non-Goals

**Goals:**
- Portal propietario funcional con todas las secciones del backend existente
- Establecer patrón de estructura de carpetas, servicios y componentes para los portales siguientes
- Placeholder visible para sección FLEX (activable sin rediseño)

**Non-Goals:**
- Notificaciones en tiempo real (WebSocket/push)
- Edición de datos de propietario/plaza desde el portal (solo lectura + acciones específicas como delegación, RSVP)
- Subida de adjuntos a incidencias desde el portal (el endpoint existe pero no es prioritario en MVP)

## Decisions

### 1. Estructura de carpetas por feature dentro de `propietario/`

```
propietario/
  propietario-shell.ts       ← layout con sidebar + router-outlet (existente, ampliar)
  propietario.routes.ts      ← rutas hijas (existente, vacío → rellenar)
  services/                  ← servicios Angular del portal
    propietario-api.service.ts
    contratos.service.ts
    pagos.service.ts
    comunidad.service.ts
    incidencias-portal.service.ts
  dashboard/
  plazas/
  contratos/
  pagos/
  comunicados/
  reuniones/
  documentos/
  directorio/
  incidencias/
  sugerencias/
```

Cada sección es un componente standalone lazy-loaded. Se sigue el mismo patrón del `admin/dashboard/` existente.

### 2. Shell con sidebar Material Navigation Drawer

El `PropietarioShellComponent` pasa de ser un wrapper mínimo a un layout completo con `MatSidenav` + `MatToolbar`. El sidebar lista las secciones con `routerLink` y `routerLinkActive`. En móvil el drawer es `mode="over"`, en desktop `mode="side"` (media query con `BreakpointObserver`).

**Alternativa considerada:** Usar un layout genérico compartido entre portales. Descartado porque cada portal tiene secciones distintas y la complejidad de un layout genérico parametrizable supera el beneficio en este momento.

### 3. Servicios Angular por dominio, no por endpoint

En lugar de un servicio por endpoint, se agrupan por dominio funcional:
- `PropietarioApiService`: plazas propias + delegación
- `ContratosService`: contratos de alquiler
- `PagosService`: pagos alquiler + cuotas comunidad
- `ComunidadService`: comunicados, reuniones, documentos, directorio (todos son lectura desde el portal)
- `IncidenciasPortalService`: incidencias + sugerencias del propietario

Todos usan `inject(HttpClient)` con el patrón `map(r => r.data)` ya establecido en los servicios existentes.

### 4. Placeholder FLEX con `FeatureService`

La entrada "Parking Flex" en el sidebar usa `@if (featureService.isActive('FLEX'))`. Si el módulo no está activo, la entrada no aparece. Cuando esté activo, navega a `/propietario/flex` (ruta futura). Este patrón no requiere rediseño del sidebar al activar.

### 5. Descarga de ficheros (documentos y recibos)

Los endpoints de descarga devuelven bytes binarios. En Angular se usa `HttpClient.get(url, { responseType: 'blob' })` y se crea un `<a>` dinámico con `URL.createObjectURL`. Se encapsula en un método `descargar(url, nombre)` dentro del servicio correspondiente para no repetir la lógica.

### 6. Marca de lectura de comunicados

Al navegar al detalle de un comunicado, el componente llama a `POST /api/v1/comunicados/{id}/leer` en `ngOnInit`. La petición es fire-and-forget (no bloquea la renderización). El listado recarga al volver para reflejar el estado actualizado.

## Risks / Trade-offs

- **Sin tests E2E en este change**: La verificación es manual con `dev-up`. Los tests de integración del backend ya cubren la API; los tests Angular E2E se planificarán en un change transversal posterior.
- **Sidebar en móvil**: El comportamiento del `MatSidenav` en móvil requiere prueba manual. → Usar `BreakpointObserver` del CDK es el enfoque recomendado por Angular Material.
