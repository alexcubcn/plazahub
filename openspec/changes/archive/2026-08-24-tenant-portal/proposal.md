## Why

El portal del inquilino existe como un shell vacío (`InquilinoShellComponent` con un `RouterOutlet` sin rutas ni componentes). El backend necesario para el inquilino ya está implementado: contratos, pagos (incluido el flujo de notificación Bizum), comunicados, reuniones, documentos, directorio e incidencias. Este change cierra la brecha entre el backend completo y la experiencia del inquilino.

## What Changes

- **Shell y routing** del portal `/inquilino/*` con sidebar de navegación
- **Mi contrato**: detalle del contrato activo (plaza, propietario, fechas, importe)
- **Mis pagos**: listado de pagos pendientes y histórico; flujo de notificación Bizum ("He realizado el pago") que activa el estado `NOTIFICADO_POR_INQUILINO`
- **Comunidad (lectura)**: comunicados, reuniones (RSVP), documentos, directorio
- **Mis incidencias**: crear incidencias y ver su estado
- **Quejas y sugerencias**: enviar quejas/sugerencias (opcionalmente anónimas)
- **Nuevo endpoint backend**: `GET /api/v1/inquilino/mi-contrato` para que el inquilino obtenga su contrato activo directamente (sin conocer el ID previo)

## Capabilities

### New Capabilities

- `tenant-portal`: Portal Angular para INQUILINO — shell con sidebar, contrato activo, pagos con flujo Bizum, comunidad en lectura, incidencias y sugerencias

### Modified Capabilities

- `angular-shell`: añadir rutas hijas lazy-loaded bajo `/inquilino` (paralelo a lo hecho en `owner-portal`)
- `rental-contracts`: nuevo endpoint `GET /api/v1/inquilino/mi-contrato` que devuelve el contrato activo del inquilino autenticado

## Impact

- **Nuevo fichero Angular**: `plazahub-web/src/app/inquilino/` (shell, routes, servicios, componentes)
- **Nuevo endpoint .NET**: `InquilinoController.cs` con `GET /api/v1/inquilino/mi-contrato`
- **Sin cambios** en base de datos ni migraciones EF Core
- **Sin cambios** en endpoints existentes (contratos, pagos, comunicados, incidencias, sugerencias — todos ya filtran por rol)
