## 1. Dependencias y configuración

- [x] 1.1 Añadir paquete NuGet `ClosedXML` a `src/PlazaHub.Infrastructure`: `dotnet add src/PlazaHub.Infrastructure package ClosedXML`.
- [x] 1.2 Añadir paquetes npm `ng2-charts` y `chart.js` al proyecto Angular: `npm install ng2-charts chart.js` en `plazahub-web/`.

## 2. DTOs de reporting

- [x] 2.1 Crear `src/PlazaHub.Application/Contracts/ReportingDtos.cs` con los siguientes records: `ResumenFinancieroResponse` (IngresosAlquilerMesActual, CuotasRecaudadasMesActual, TotalMorosos, ImporteMorosos, ContratosActivos, IbanComunidad?), `OcupacionPlazasResponse` (Total, Disponibles, Alquiladas, EnVenta, UsoPropio, Mantenimiento, PorcentajeOcupacion), `SerieTemporalPoint` (Periodo, Importe, Cantidad), `SerieTemporalResponse` (Tipo, Puntos: List\<SerieTemporalPoint\>).

## 3. Servicio de agregación — ReportingService

- [x] 3.1 Crear `src/PlazaHub.Infrastructure/Reporting/ReportingService.cs` con método `GetResumenFinancieroAsync(Guid parkingId, CancellationToken ct)` → `ResumenFinancieroResponse`: suma `PagoAlquiler` confirmados del mes actual, suma `PagoComunidad` PAGADA del mes actual, conteo e importe MOROSO, conteo contratos ACTIVO, IBAN de `ConfiguracionComunidad`.
- [x] 3.2 Añadir método `GetOcupacionAsync(Guid parkingId, CancellationToken ct)` → `OcupacionPlazasResponse`: GROUP BY `Estado` sobre `PlazasParking` del parking.
- [x] 3.3 Añadir método `GetSeriesAsync(Guid parkingId, string tipo, int meses, CancellationToken ct)` → `SerieTemporalResponse`: genera N puntos mensuales según tipo (`INGRESOS_ALQUILER` → suma PagoAlquiler confirmados por periodo; `CUOTAS_RECAUDADAS` → suma PagoComunidad PAGADA por periodo; `MOROSOS_ACUMULADOS` → count PagoComunidad MOROSO por periodo). Lanza `ArgumentException` si tipo no válido.
- [x] 3.4 Registrar `ReportingService` como `AddScoped` en `ServiceCollectionExtensions`.

## 4. Servicio de exportación Excel — ExcelExportService

- [x] 4.1 Crear `src/PlazaHub.Infrastructure/Reporting/ExcelExportService.cs` con método `ExportMorosasAsync(Guid parkingId, AppDbContext db, CancellationToken ct)` → `Stream`: genera Excel con columnas Propietario, NIF, Email, Teléfono, Concepto, Importe, Fecha Vencimiento, Días de Mora. Cabecera con nombre del parking y fecha de generación.
- [x] 4.2 Añadir método `ExportPagosAlquilerAsync(Guid parkingId, string? mes, string? estado, AppDbContext db, CancellationToken ct)` → `Stream`: columnas Plaza, Propietario, Inquilino, Periodo, Importe, Método, Estado, Fecha Pago.
- [x] 4.3 Añadir método `ExportCuotasAsync(Guid parkingId, Guid? conceptoId, string? estado, AppDbContext db, CancellationToken ct)` → `Stream`: columnas Propietario, NIF, Concepto, Periodo, Importe, Estado, Fecha Pago.
- [x] 4.4 Añadir método `ExportTurnosAsync(Guid parkingId, DateTime? desde, DateTime? hasta, AppDbContext db, CancellationToken ct)` → `Stream`: columnas Gestor, Fecha Apertura, Fecha Cierre, Efectivo Cobrado, Entregado a Propietarios, En Caja al Cierre.
- [x] 4.5 Registrar `ExcelExportService` como `AddScoped` en `ServiceCollectionExtensions`.

## 5. Controlador — ReportingController

- [x] 5.1 Crear `src/PlazaHub.Api/Controllers/ReportingController.cs` con ruta `api/v{version:apiVersion}/reporting` y `[Authorize(Roles = "ADMIN,SUPER_ADMIN")]` a nivel de controlador.
- [x] 5.2 Implementar `GET /reporting/financiero` → llama a `ReportingService.GetResumenFinancieroAsync`, devuelve `ApiResponse<ResumenFinancieroResponse>` HTTP 200.
- [x] 5.3 Implementar `GET /reporting/ocupacion` → llama a `ReportingService.GetOcupacionAsync`, devuelve `ApiResponse<OcupacionPlazasResponse>` HTTP 200.
- [x] 5.4 Implementar `GET /reporting/series` con query params `tipo` y `meses` (default 6, max 12) → llama a `ReportingService.GetSeriesAsync`, devuelve `ApiResponse<SerieTemporalResponse>` HTTP 200 o HTTP 422 si tipo inválido.
- [x] 5.5 Implementar `GET /reporting/morosos/export` → llama a `ExcelExportService.ExportMorosasAsync`, devuelve `FileStreamResult` con content-type `application/vnd.openxmlformats-officedocument.spreadsheetml.sheet` y filename `morosos-{slug}-{fecha:yyyyMMdd}.xlsx`.
- [x] 5.6 Implementar `GET /reporting/pagos-alquiler/export` con query params `mes?` y `estado?` → devuelve Excel con `File(stream, contentType, filename)`.
- [x] 5.7 Implementar `GET /reporting/cuotas/export` con query params `conceptoId?` y `estado?` → devuelve Excel.
- [x] 5.8 Implementar `GET /reporting/turnos/export` con query params `desde?` y `hasta?` (default: últimos 30 días) → devuelve Excel.

## 6. Frontend Angular — Módulo de dashboard

- [x] 6.1 Importar `BaseChartDirective` de `ng2-charts` y `provideCharts`, `withDefaultRegisterables` de `chart.js` en el módulo o standalone component del dashboard. Registrar en `app.config.ts` o en el componente.
- [x] 6.2 Crear componente standalone `plazahub-web/src/app/admin/dashboard/dashboard.component.ts` con inyección de `HttpClient` y `ReportingService` Angular.
- [x] 6.3 Crear `plazahub-web/src/app/admin/services/reporting.service.ts` con métodos: `getResumenFinanciero()`, `getOcupacion()`, `getSeries(tipo, meses)`, `downloadExcel(endpoint)` (devuelve `Blob` para descarga).
- [x] 6.4 Implementar las 4 tarjetas KPI en el template del dashboard: Ingresos del mes, Cuotas recaudadas, Nº morosos, % Ocupación. Mostrar skeleton loader mientras carga.
- [x] 6.5 Implementar gráfica de barras de ingresos por mes (últimos 6 meses) usando `<canvas baseChart>` con `type="bar"`. Datos de `getSeries('INGRESOS_ALQUILER', 6)`. Añadir `aria-label`.
- [x] 6.6 Implementar gráfica de dona de distribución de estados de pago de comunidad (PENDIENTE/PAGADA/MOROSO) usando `type="doughnut"`. Colores de design tokens. Añadir `aria-label`.
- [x] 6.7 Implementar gráfica de dona de ocupación de plazas por estado usando `type="doughnut"`. Datos de `getOcupacion()`. Añadir `aria-label`.
- [x] 6.8 Implementar tabla de últimos 5 turnos cerrados con columnas: Gestor, Fecha, Efectivo cobrado, Entregado, En caja.
- [x] 6.9 Implementar botones de descarga Excel con indicador de carga (spinner) durante la descarga: Morosos, Pagos alquiler mes actual, Cuotas mes actual, Turnos mes actual.
- [x] 6.10 Añadir ruta `/admin/dashboard` en el router Angular con `AuthGuard` (roles ADMIN, SUPER_ADMIN) y lazy loading del componente.

## 7. Tests de integración

- [x] 7.1 Crear `tests/PlazaHub.IntegrationTests/Reporting/ReportingTests.cs` [Collection("Integration")] con escenarios: `GET /reporting/financiero` devuelve 200 con estructura correcta, `GET /reporting/ocupacion` devuelve conteos correctos, `GET /reporting/series?tipo=INGRESOS_ALQUILER&meses=3` devuelve array de 3 puntos, tipo inválido devuelve 422, PROPIETARIO recibe 403 en cualquier endpoint de reporting.
- [x] 7.2 Añadir escenarios de export Excel: `GET /reporting/morosos/export` devuelve 200 con `Content-Type` correcto y `Content-Disposition` con filename, `GET /reporting/pagos-alquiler/export?mes=2026-08` devuelve Excel válido (verificar que el stream no está vacío y el content-type es correcto).
- [x] 7.3 Ejecutar `dotnet test` — todos los tests deben pasar (suite completa incluyendo Payments y Community).

## 8. Verificación

- [x] 8.1 `dotnet build` — sin errores ni warnings.
- [x] 8.2 Levantar entorno (`dev-up`) y verificar en Swagger: resumen financiero, ocupación, series, y al menos una descarga Excel que abra correctamente en Numbers/Excel.
- [x] 8.3 Verificar en Angular (`localhost:4200`) que el dashboard carga, las gráficas se renderizan y los botones de descarga funcionan.
