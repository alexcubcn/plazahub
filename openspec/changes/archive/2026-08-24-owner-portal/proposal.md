## Why

El módulo `propietario` de Angular existe pero está vacío (solo un `RouterOutlet` sin rutas ni componentes). Todo el backend necesario está implementado: plazas, contratos, pagos, comunicados, reuniones, documentos, directorio, incidencias y sugerencias. El portal propietario cierra la brecha entre el backend completo y la experiencia de usuario del rol más importante de la plataforma.

## What Changes

- **Navigation sidebar** con todas las secciones del portal propietario
- **Dashboard** con resumen: mis plazas, contratos activos, pagos pendientes, comunicados no leídos
- **Mis plazas**: listado con estado, delegación a gestor por plaza individual
- **Mis contratos**: contratos de alquiler activos/históricos con detalle
- **Mis pagos**: pagos de alquiler + cuotas de comunidad, con estados y descarga de recibo PDF
- **Comunidad → Comunicados**: listado con indicador leído/no leído, detalle con marca de lectura automática
- **Comunidad → Reuniones**: convocatorias con RSVP (Confirmar / Rechazar asistencia)
- **Comunidad → Documentos**: listado con descarga de versión vigente
- **Comunidad → Directorio**: listado de contactos importantes del parking
- **Incidencias**: crear nueva, listado propio con estado, detalle
- **Quejas y sugerencias**: crear nueva (con opción anónima), listado propio
- **Placeholder FLEX**: sección en el sidebar visible solo si el módulo FLEX está activo en el parking (guard `FeatureGuard`), diseñada para no requerir rediseño al activar

## Capabilities

### New Capabilities
- `owner-portal`: Shell, navegación, rutas y todos los componentes del portal propietario en Angular

### Modified Capabilities
- `angular-shell`: Añadir rutas hijas a la ruta `/propietario` (actualmente sin `loadChildren`)

## Impact

- **Angular**: nuevos componentes, servicios y rutas bajo `plazahub-web/src/app/propietario/`
- **Servicios Angular**: `PlazaService` (propietario), `ContratoService`, `PagoService`, `ComunicadoService`, `ReunionService`, `DocumentoService`, `DirectorioService`, `IncidenciaService`, `SugerenciaService`
- **Rutas**: `/propietario/dashboard`, `/propietario/plazas`, `/propietario/contratos`, `/propietario/pagos`, `/propietario/comunicados`, `/propietario/reuniones`, `/propietario/documentos`, `/propietario/directorio`, `/propietario/incidencias`, `/propietario/sugerencias`
- **app.routes.ts**: añadir `loadChildren` a la ruta `/propietario`
- **Guards**: `authGuard` + `roleGuard` ya existen; `FeatureGuard` para sección FLEX
