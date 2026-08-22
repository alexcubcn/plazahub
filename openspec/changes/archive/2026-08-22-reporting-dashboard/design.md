## Context

El proyecto PlazaHub acumula datos operativos desde los changes 9–11: turnos de gestor (`Turno`, `CierreTurno`), pagos de alquiler (`PagoAlquiler`), cuotas y morosos (`PagoComunidad`, `ConceptoComunidad`) y estados de plazas (`PlazaParking`). Toda esa información existe en PostgreSQL pero no hay ninguna capa de agregación ni exports. El ADMIN gestiona el día a día sin visibilidad financiera consolidada.

Este change añade una capa de reporting sin tocar el modelo de dominio: solo lecturas agregadas sobre tablas existentes, exportación Excel y un componente Angular de dashboard.

## Goals / Non-Goals

**Goals:**
- Endpoints de datos agregados (financiero, ocupación, series temporales) bajo `/api/v1/reporting/`
- Exportación Excel para morosos, pagos de alquiler, cuotas y turnos usando ClosedXML
- Componente Angular `/admin/dashboard` con KPIs, 3 gráficas Chart.js y botones de descarga
- Tests de integración para todos los endpoints de reporting

**Non-Goals:**
- Dashboard multi-parking global para SUPER_ADMIN (se añadirá en `superadmin-portal`)
- Reporting de módulo Flex (se añadirá cuando se implemente `flex-parking`)
- Notificaciones automáticas basadas en umbrales (ej. "alerta si morosos > 10%")
- Persistencia de informes generados (se generan bajo demanda, sin caché en DB)
- Exportación a PDF (solo Excel en este change)

## Decisions

### D1 — ClosedXML para generación de Excel
**Decisión**: usar `ClosedXML` (MIT, sin dependencias de Office, .NET 9 compatible).
**Alternativas descartadas**:
- `EPPlus`: requiere licencia comercial para uso en SaaS.
- `NPOI`: API más verbose, menos mantenida en .NET moderno.
- `DocumentFormat.OpenXml` (SDK oficial): API de bajo nivel, más código para el mismo resultado.

ClosedXML devuelve el stream directamente: `File(stream, contentType, filename)` desde el controlador. Sin ficheros temporales en disco.

### D2 — ng2-charts + Chart.js para gráficas Angular
**Decisión**: `ng2-charts` v6 (wrapper oficial Angular para Chart.js v4).
**Alternativas descartadas**:
- `ngx-charts`: requiere D3.js, más pesado, overkill para las gráficas necesarias.
- `ApexCharts` / `ECharts`: librerías más completas pero innecesarias para este scope.
- Canvas puro: demasiado código manual para mantener.

Chart.js pesa ~60KB gzipped. ng2-charts proporciona componentes Angular nativos (`<canvas baseChart>`). Tipos de gráfica usados: `bar` (ingresos por mes), `doughnut` (distribución pagos y ocupación plazas).

### D3 — Capa de servicio `ReportingService` en Infrastructure
**Decisión**: crear `src/PlazaHub.Infrastructure/Reporting/ReportingService.cs` con métodos de agregación SQL vía LINQ/EF Core. El controlador `ReportingController` solo orquesta: llama al servicio, mapea DTOs, devuelve respuesta o stream Excel.

No se crean vistas materializadas ni procedimientos almacenados en este change. Las consultas son suficientemente simples (GROUP BY, SUM, COUNT sobre pocas filas por parking). Si la carga crece, se añade caché o vistas en un change futuro.

### D4 — Endpoints de series temporales como consulta dinámica
**Decisión**: un único endpoint `GET /api/v1/reporting/series?tipo=&meses=` en lugar de un endpoint por tipo de métrica. El parámetro `tipo` es un enum de string: `INGRESOS_ALQUILER`, `CUOTAS_RECAUDADAS`, `MOROSOS_ACUMULADOS`. Máximo 12 meses.

**Rationale**: el frontend necesita flexibilidad para construir distintas gráficas sin proliferación de endpoints. El switch en el servicio es simple y testeable.

### D5 — Seguridad: todos los endpoints bajo [Authorize(Roles = "ADMIN,SUPER_ADMIN")]
Los datos financieros son sensibles. GESTOR, PROPIETARIO e INQUILINO no tienen acceso. SUPER_ADMIN ve datos del parking resuelto por tenant (no todos los parkings a la vez — eso va en `superadmin-portal`).

### D6 — Descarga Excel como stream directo (sin URL firmada)
Los ficheros Excel se generan en memoria y se devuelven directamente como `FileStreamResult`. No se suben a ningún almacenamiento externo. Ventajas: sin latencia de upload, sin gestión de expiración de URLs, datos nunca abandonan el servidor. Desventaja: genera carga de CPU en el servidor en exports grandes (no relevante para el MVP con pocos cientos de filas).

## Risks / Trade-offs

- **Consultas lentas con muchos datos**: las agregaciones GROUP BY sobre `PagosAlquiler` sin índice compuesto en `(ParkingId, Periodo)` pueden ser lentas si hay miles de registros. Mitigación: los índices `IX_PagosAlquiler_ParkingId` ya existen; si se detecta lentitud en producción se añade índice compuesto en un migration dedicado.
- **Exports Excel bloqueantes**: ClosedXML genera el Excel en memoria de forma síncrona. Para exports grandes (>10.000 filas) podría impactar el thread pool. Mitigación: en MVP el volumen es bajo (350 plazas max). Si escala, se añade generación en background con polling.
- **ng2-charts bundle size**: Chart.js añade ~60KB gzipped al bundle Angular. Mitigación: lazy-loading del módulo de dashboard (solo se carga cuando el ADMIN accede a `/admin/dashboard`).
