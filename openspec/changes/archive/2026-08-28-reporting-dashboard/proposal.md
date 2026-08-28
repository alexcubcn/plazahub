## Why

El panel de administración carece de visibilidad sobre el estado económico y operacional del parking. ADMIN y SUPER_ADMIN no pueden consultar KPIs del mes, tendencias de ingresos ni exportar datos para contabilidad externa sin extraer la información manualmente de la base de datos. Este change implementa el dashboard de reporting ya especificado (specs `financial-reporting`, `operational-reporting`, `reporting-ui`).

## What Changes

- **Nuevo controlador backend** `ReportingController` con 6 endpoints:
  - `GET /api/v1/reporting/financiero` — resumen financiero del mes (ingresos alquiler, cuotas, morosos, contratos activos)
  - `GET /api/v1/reporting/ocupacion` — conteo de plazas por estado y % ocupación
  - `GET /api/v1/reporting/series` — series temporales mensuales para gráficas (INGRESOS_ALQUILER, CUOTAS_RECAUDADAS, MOROSOS_ACUMULADOS)
  - `GET /api/v1/reporting/morosos/export` — Excel de morosos (ClosedXML)
  - `GET /api/v1/reporting/pagos-alquiler/export` — Excel de pagos de alquiler filtrable por mes/estado
  - `GET /api/v1/reporting/cuotas/export` — Excel de cuotas de comunidad filtrable por concepto/estado
  - `GET /api/v1/reporting/turnos/export` — Excel de cierres de turno por rango de fechas
- **Nueva dependencia NuGet**: `ClosedXML` para generación de ficheros `.xlsx`
- **Nueva sección Angular en `/admin/dashboard`**: sustituye o enriquece la vista actual con KPI cards, gráficas Chart.js (via `ng2-charts`) e ingresos, morosos y ocupación, tabla de últimos turnos, y botones de exportación Excel
- **Nueva dependencia npm**: `ng2-charts` + `chart.js`

## Capabilities

### New Capabilities

_(ninguna — este change implementa specs ya existentes)_

### Modified Capabilities

- `financial-reporting`: implementación de los endpoints ya especificados (sin cambio de requirements)
- `operational-reporting`: implementación de los endpoints ya especificados (sin cambio de requirements)
- `reporting-ui`: implementación del dashboard Angular ya especificado (sin cambio de requirements)

## Impact

- **Backend**: nuevo `ReportingController` en `ParkingHub.Api`; lógica de agregación y generación Excel en queries EF Core directas (sin capa de servicio independiente, dado el volumen acotado del MVP)
- **NuGet**: `ClosedXML` (licencia MIT, sin dependencias pesadas)
- **Frontend**: `plazahub-web` — nueva sección en la ruta `/admin/dashboard`, `ng2-charts` y `chart.js` como dependencias npm; impacto en bundle size moderado (~200 KB minificado)
- **Autorización**: todos los endpoints restringidos a roles ADMIN y SUPER_ADMIN; tenant-scoped por el middleware existente
- **No hay migraciones**: todos los datos provienen de entidades existentes (PagoAlquiler, PagoComunidad, PlazaParking, CierreTurno)
