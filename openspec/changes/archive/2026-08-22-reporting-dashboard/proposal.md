## Why

Los administradores de parking necesitan visibilidad financiera y operativa en tiempo real para tomar decisiones: conocer el estado del fondo económico, identificar morosos, controlar la ocupación de plazas y revisar el cuadre de turnos del gestor. Hoy esa información existe en la base de datos pero no es accesible de forma agregada ni exportable. Con los datos de pagos, cuotas, turnos y plazas ya disponibles desde los changes 9–11, el momento de construir el dashboard es ahora, antes de los portales.

## What Changes

- **Nuevos endpoints de datos agregados** bajo `GET /api/v1/reporting/...` accesibles para ADMIN y SUPER_ADMIN (filtrando siempre por parking del tenant).
- **Exportación a Excel** (.xlsx) de los principales listados: pagos de alquiler, cuotas de comunidad, morosos, resumen de turnos.
- **Componente Angular de dashboard** en `/admin/dashboard` con gráficas interactivas usando Chart.js vía ng2-charts: fondo económico (ingresos vs gastos), distribución de pagos (al día / morosos / pendientes), ocupación de plazas por estado, resumen de turnos del gestor.
- **Instalación de ClosedXML** en el proyecto .NET para generación de ficheros Excel sin dependencias de Office.
- **Instalación de ng2-charts + Chart.js** en el proyecto Angular.

## Capabilities

### New Capabilities

- `financial-reporting`: Endpoints de datos agregados financieros (ingresos alquiler, cuotas recaudadas, morosos, fondo disponible estimado) y exportación a Excel.
- `operational-reporting`: Endpoints de datos operativos (ocupación de plazas por estado, resumen de turnos del gestor) y exportación a Excel.
- `reporting-ui`: Componente Angular de dashboard con gráficas Chart.js y botones de descarga Excel. Accesible desde el portal del administrador.

### Modified Capabilities

_(ninguna — este change no modifica requisitos existentes, solo añade nuevas capacidades)_

## Impact

- **Backend**: nuevo proyecto/carpeta `src/PlazaHub.Infrastructure/Reporting/` con servicios de agregación. Nuevos endpoints en `src/PlazaHub.Api/Controllers/ReportingController.cs`. Dependencia NuGet: `ClosedXML`.
- **Frontend**: nuevo módulo Angular en `plazahub-web/src/app/admin/dashboard/`. Dependencias npm: `ng2-charts`, `chart.js`.
- **Base de datos**: sin migraciones — los datos se leen de tablas existentes (`PagosAlquiler`, `PagosComunidad`, `Turnos`, `PlazasParking`).
- **Seguridad**: todos los endpoints bajo `[Authorize(Roles = "ADMIN,SUPER_ADMIN")]`. SUPER_ADMIN ve datos del parking resuelto por tenant (igual que ADMIN — no es una vista global multi-parking en este change).
- **Tests**: tests de integración para los endpoints de reporting y exportación Excel.
