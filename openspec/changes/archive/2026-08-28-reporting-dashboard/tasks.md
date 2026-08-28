## 1. Backend — Dependencias y servicios

- [x] 1.1 Añadir `ClosedXML` al `.csproj` de Infrastructure
- [x] 1.2 Crear `ReportingService` con métodos `GetResumenFinancieroAsync`, `GetOcupacionAsync`, `GetSeriesAsync`
- [x] 1.3 Crear `ExcelExportService` con métodos `ExportMorosasAsync`, `ExportPagosAlquilerAsync`, `ExportCuotasAsync`, `ExportTurnosAsync`
- [x] 1.4 Registrar `ReportingService` y `ExcelExportService` en el contenedor DI

## 2. Backend — ReportingController

- [x] 2.1 `GET /api/v1/reporting/financiero` — resumen financiero del mes (ingresos alquiler, cuotas, morosos, contratos activos)
- [x] 2.2 `GET /api/v1/reporting/ocupacion` — conteo de plazas por estado y % ocupación
- [x] 2.3 `GET /api/v1/reporting/series?tipo=&meses=` — series temporales (INGRESOS_ALQUILER, CUOTAS_RECAUDADAS, MOROSOS_ACUMULADOS) con 422 para tipo inválido
- [x] 2.4 `GET /api/v1/reporting/morosos/export` — descarga Excel morosos
- [x] 2.5 `GET /api/v1/reporting/pagos-alquiler/export?mes=&estado=` — descarga Excel pagos alquiler
- [x] 2.6 `GET /api/v1/reporting/cuotas/export?conceptoId=&estado=` — descarga Excel cuotas comunidad
- [x] 2.7 `GET /api/v1/reporting/turnos/export?desde=&hasta=` — descarga Excel cierres de turno (sin rango: últimos 30 días)
- [x] 2.8 Añadir conteos por estado (pendiente, pagada, moroso) a `ResumenFinancieroResponse` para poblar la gráfica de distribución de pagos comunidad
- [x] 2.9 `GET /api/v1/reporting/turnos/resumen` — devuelve los últimos 5 cierres de turno como JSON (gestor, apertura, cierre, efectivoCobrado, entregadoPropietarios, enCajaCierre) para la tabla del dashboard

## 3. Frontend — Configuración

- [x] 3.1 Añadir `ng2-charts` y `chart.js` a `package.json`
- [x] 3.2 Registrar `provideCharts(withDefaultRegisterables())` en `app.config.ts`
- [x] 3.3 Crear `ReportingService` Angular con métodos `getResumenFinanciero()`, `getOcupacion()`, `getSeries()`, `downloadExcel()`

## 4. Frontend — Dashboard `/admin/dashboard`

- [x] 4.1 KPI cards: ingresos alquiler mes, cuotas recaudadas mes, nº morosos + importe, % ocupación + plazas
- [x] 4.2 Gráfica de barras: ingresos alquiler últimos 6 meses (Chart.js via ng2-charts)
- [x] 4.3 Gráfica de tarta: distribución de estados de pagos comunidad (PENDIENTE / PAGADA / MOROSO) con datos reales del backend (usar conteos de task 2.8)
- [x] 4.4 Gráfica de tarta: ocupación de plazas por estado con datos reales
- [x] 4.5 Tabla de últimos 5 turnos cerrados (gestor, fecha apertura/cierre, efectivo cobrado, entregado, en caja) usando endpoint de task 2.9
- [x] 4.6 Botones de exportación Excel (morosos, pagos alquiler, cuotas, turnos) con descarga blob via HttpClient
- [x] 4.7 Spinner de carga mientras se obtienen datos iniciales; aria-labels en todos los canvas

## 5. Tests de integración

- [x] 5.1 Test: `GET /api/v1/reporting/financiero` devuelve 200 con campos correctos (ADMIN autenticado, tenant barcelona)
- [x] 5.2 Test: `GET /api/v1/reporting/ocupacion` devuelve 200 con conteos sumados correctamente
- [x] 5.3 Test: `GET /api/v1/reporting/series?tipo=INGRESOS_ALQUILER&meses=6` devuelve 6 puntos
- [x] 5.4 Test: `GET /api/v1/reporting/series?tipo=INVENTADO` devuelve 422
- [x] 5.5 Test: `GET /api/v1/reporting/morosos/export` devuelve 200 con Content-Type xlsx
- [x] 5.6 Test: acceso a cualquier endpoint de reporting con rol PROPIETARIO devuelve 403

## 6. Verificación en navegador

- [x] 6.1 `./scripts/dev-up.sh` — API y Angular arrancan sin errores de compilación
- [x] 6.2 Login como ADMIN, navegar a `/admin/dashboard` y verificar KPIs, gráficas y botones de exportación
- [x] 6.3 Verificar que la descarga de Excel (morosos) genera un `.xlsx` válido
- [x] 6.4 Verificar gráfica de pagos comunidad con datos reales (PENDIENTE/PAGADA/MOROSO) y tabla de turnos
