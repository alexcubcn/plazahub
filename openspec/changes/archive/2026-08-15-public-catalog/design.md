## Context

El backend ya expone `GET /api/v1/spots`, `GET /api/v1/spots/{id}`, `GET /api/v1/spots/{id}/anuncio-venta` y `POST /api/v1/anuncios-venta/{anuncioId}/contactos`. No existe todavía ningún proyecto Angular; este change arranca desde cero el frontend público en `src/PlazaHub.Web/`. El backend necesita un endpoint nuevo (`GET /api/v1/parkings/current`) que Angular usará para inicializar el shell. No hay migraciones de base de datos.

## Goals / Non-Goals

**Goals:**
- Nuevo proyecto Angular standalone (Angular 17+, sin NgModules) bajo `src/PlazaHub.Web/`
- Shell público con header/footer, routing raíz y `FeatureService`
- Listados de alquiler y compra con filtros y tarjetas
- Fichas de detalle con galería y formularios (compra funcional, alquiler placeholder)
- Página `/aparcar-ahora` placeholder
- SEO básico con Angular Meta
- Endpoint `GET /api/v1/parkings/current` en el backend

**Non-Goals:**
- Autenticación Angular (portales de admin/gestor/propietario van en changes posteriores)
- Formulario de solicitud de alquiler real (Change 7)
- Integración con módulo FLEX (Change 12)
- Paginación del listado (Change 6 devuelve todos los resultados)
- Angular SSR/prerendering

## Decisions

### Angular standalone components vs NgModules
**Decisión:** Standalone components (Angular 17+).  
**Motivo:** NgModules añaden boilerplate sin beneficio en un proyecto nuevo. Standalone es el patrón recomendado desde Angular 15 y la dirección estratégica del framework. `bootstrapApplication()` en `main.ts` como entry point.

### Angular Material vs CSS propio
**Decisión:** Angular Material para componentes UI (cards, inputs, buttons, select).  
**Motivo:** Evita reinventar componentes accesibles y de diseño consistente. El tema se personaliza con colores de marca sin overhead significativo en bundle size. Alternativa considerada: Tailwind CSS — rechazado porque añade complejidad de build sin ventajas claras sobre Material en un SPA B2C.

### Estado de los filtros: local vs URL
**Decisión:** Filtros en query params de la URL (`/plazas/alquiler?tipoVehiculo=MOTO&planta=-1`).  
**Motivo:** Permite compartir URLs filtradas, soporta navegación con botón atrás y facilita implementar bookmarks futuros. El coste es mínimo: un `ActivatedRoute` subscription en el componente de listado.

### HTTP Client: HttpClient vs fetch nativo
**Decisión:** `HttpClient` de Angular con `provideHttpClient(withFetch())`.  
**Motivo:** Integración con interceptors (para añadir JWT en changes futuros), manejo de errores centralizado y tipado. `withFetch()` mejora rendimiento en runtimes modernos.

### FeatureService: eager vs lazy
**Decisión:** `APP_INITIALIZER` para cargar módulos activos antes del primer render.  
**Motivo:** Evita un flash del enlace "Aparcar ahora" que luego desaparece. La llamada HTTP ocurre una vez al inicio y el resultado se cachea en el servicio. El overhead es aceptable (~50ms extra en primer load).

### Estructura de carpetas Angular
```
src/PlazaHub.Web/src/app/
  core/           ← FeatureService, ParkingService, interceptors
  public/         ← Shell público + páginas
    layout/       ← HeaderComponent, FooterComponent
    catalog/      ← Listados y fichas
      alquiler/
      comprar/
    aparcar-ahora/
  shared/         ← SpotCardComponent, GaleriaComponent, etc.
```

### Nuevo endpoint backend GET /api/v1/parkings/current
**Decisión:** Nuevo endpoint en `ParkingsController` (AllowAnonymous) que lee el parking del `ICurrentParkingContext` ya inyectado en el request y devuelve id, slug, nombre y módulos activos.  
**Motivo:** El parking ya está resuelto por el middleware de tenancy. Solo necesitamos proyectar los datos que Angular necesita. Sin nueva query pesada.

## Risks / Trade-offs

- **Riesgo:** CORS no configurado — Angular en `localhost:4200` llama a la API en `localhost:5001`.  
  **Mitigación:** Añadir política CORS en `Program.cs` para desarrollo que permita `http://localhost:4200`. En producción, el subdominio del parking sirve tanto la API como el frontend estático (configuración de Coolify).

- **Riesgo:** `GET /api/v1/spots` devuelve todos los campos de todas las plazas sin paginación — puede ser lento si hay muchas plazas.  
  **Mitigación:** Aceptable en MVP (la mayoría de parkings tienen <200 plazas). Se revisará en un change de optimización si hay problemas de rendimiento.

- **Riesgo:** Las fotos de plazas no tienen URL pública definida todavía.  
  **Mitigación:** Usar un campo `fotoUrl` string en el DTO de spots. Si está vacío, mostrar placeholder. La implementación real de upload de fotos queda para change posterior.

- **Riesgo:** El bundle inicial de Angular puede ser grande sin lazy loading.  
  **Mitigación:** Usar `loadComponent` y `loadChildren` para lazy-load de rutas desde el inicio. El shell (header/footer) se carga eager; catalog y aparcar-ahora se cargan lazy.
