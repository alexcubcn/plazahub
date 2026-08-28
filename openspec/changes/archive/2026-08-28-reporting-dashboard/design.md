## Context

El portal `/admin/dashboard` actual es un placeholder. ADMIN y SUPER_ADMIN no tienen visibilidad sobre el estado financiero ni operacional del parking. Los specs `financial-reporting`, `operational-reporting` y `reporting-ui` ya describen completamente lo que hay que construir. Este diseño define las decisiones técnicas para implementarlo.

El sistema tiene EF Core con acceso directo a `PagoAlquiler`, `PagoComunidad`, `PlazaParking`, `CierreTurno` y entidades relacionadas. No hay capa de servicio de reporting preexistente.

## Goals / Non-Goals

**Goals:**
- Implementar los 7 endpoints de `ReportingController` (financiero, ocupación, series, 4 exports Excel)
- Integrar ClosedXML para generación de `.xlsx`
- Construir el dashboard Angular con ng2-charts / Chart.js (KPIs, gráficas, tabla turnos, botones export)
- Mantener todo el reporting dentro del scope del tenant activo

**Non-Goals:**
- Reporting global multi-parking para SUPER_ADMIN (usa el mismo endpoint vía tenant header, no un endpoint distinto)
- Caching de resultados de reporting (volumen MVP no lo justifica)
- Gráficas en tiempo real / WebSocket
- Módulo REPORTING_AVANZADO premium (este change entrega el dashboard base para todos los parkings; el módulo premium puede ampliarlo en el futuro)

## Decisions

### 1. ReportingController sin capa de servicio adicional

Las queries de reporting son read-only, específicas de EF Core y sin reutilización previsible entre endpoints. Poner la lógica directamente en el controller (o en métodos privados dentro del mismo) evita añadir una capa de abstracción sin beneficio real en el MVP.

**Alternativa descartada**: `IReportingService` separado. Añade overhead sin beneficio hasta que haya más de un consumidor de esa lógica.

### 2. ClosedXML para generación de Excel

ClosedXML es la librería .NET MIT más madura y sin dependencias externas para `.xlsx`. La alternativa (NPOI) tiene una API más compleja y peor documentación en español.

Los ficheros se generan en memoria (`MemoryStream`) y se devuelven con `FileStreamResult`. No se guardan en disco.

### 3. Queries EF Core con proyecciones manuales para series temporales

Las series temporales (últimos N meses) se calculan con `GroupBy` sobre el campo de periodo en EF Core. Para evitar cartesian explosion con joins, las consultas de KPIs financieros se dividen en 2-3 queries independientes y se componen en el controller antes de devolver la respuesta.

**Alternativa descartada**: vistas SQL o stored procedures. Añaden complejidad de migración y dificultan el testing.

### 4. ng2-charts + Chart.js para el frontend

`ng2-charts` es el wrapper Angular oficial de Chart.js. Permite usar directamente los tipos de Chart.js y es compatible con Angular standalone components. Se instala como dependencia npm junto a `chart.js`.

**Alternativa descartada**: `ApexCharts` / `Highcharts`. Licencias más restrictivas o APIs más complejas para el caso de uso simple de este dashboard.

### 5. Dashboard en `/admin/dashboard` reemplaza el placeholder actual

La ruta ya existe en el router del admin-portal. El componente `dashboard.component.ts` actual (si existe) se reescribirá para incluir KPIs, gráficas y exportaciones.

### 6. Exportaciones Excel via enlace directo (window.open / anchor download)

El frontend dispara la descarga con un `<a>` con `href` al endpoint y `download` attribute, o con `window.open`. El token JWT se adjunta vía query param `?access_token=` solo para las descargas (alternativa segura a Authorization header en navegador sin XMLHttpRequest personalizado).

**Alternativa**: interceptor Angular que hace `HttpClient.get` con `responseType: 'blob'` y crea URL objeto. Esta opción es más robusta (mantiene el interceptor de auth estándar) y es la que se implementará.

## Risks / Trade-offs

- **Queries pesadas en parkings grandes**: `GroupBy` de EF Core en series temporales puede ser lento con miles de pagos. Mitigación: índice en `PagoAlquiler.Periodo` y `PagoComunidad.Periodo` si no existen ya. En MVP con un parking de 350 plazas no es un problema práctico.
- **Bundle size de Chart.js**: ~200 KB minificado. Se carga en lazy chunk del módulo admin, no en el bundle principal.
- **ClosedXML + MemoryStream en requests concurrentes**: sin estado compartido, cada request genera su propio stream. Sin riesgo de race condition.
- **Token en blob download**: usar `responseType: 'blob'` con el interceptor estándar evita exponer el JWT en la URL. Es la solución correcta.
