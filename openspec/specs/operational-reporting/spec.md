# Spec: Operational Reporting

**Purpose**: API endpoints para datos operacionales del parking: ocupación de plazas, series temporales para gráficas de tendencia, y exportación Excel de cierres de turno del gestor.

---

## Requirements

### Requirement: Resumen de ocupación de plazas
El sistema SHALL exponer `GET /api/v1/reporting/ocupacion` [ADMIN, SUPER_ADMIN] que devuelva el conteo de plazas por estado: DISPONIBLE, EN_VENTA, ALQUILADA, USO_PROPIO, MANTENIMIENTO, y el total de plazas del parking. Incluirá también el porcentaje de ocupación (plazas ALQUILADA / total).

#### Scenario: ADMIN consulta la ocupación actual
- **WHEN** un ADMIN llama a `GET /api/v1/reporting/ocupacion`
- **THEN** el sistema SHALL devolver HTTP 200 con: `total` (int), `disponibles` (int), `alquiladas` (int), `enVenta` (int), `usoPropio` (int), `mantenimiento` (int), `porcentajeOcupacion` (decimal, 0-100)

#### Scenario: Parking vacío devuelve conteos en cero
- **WHEN** el parking no tiene plazas registradas
- **THEN** el sistema SHALL devolver todos los conteos en 0 y `porcentajeOcupacion: 0`

---

### Requirement: Resumen de turnos del gestor exportable a Excel
El sistema SHALL exponer `GET /api/v1/reporting/turnos/export` [ADMIN, SUPER_ADMIN] con parámetro opcional `?desde=YYYY-MM-DD&hasta=YYYY-MM-DD` que genere un fichero `.xlsx` con el detalle de cierres de turno: gestor, fecha de apertura, fecha de cierre, efectivo cobrado, efectivo entregado a propietarios, efectivo en caja al cierre.

#### Scenario: ADMIN exporta turnos de un rango de fechas
- **WHEN** un ADMIN llama a `GET /api/v1/reporting/turnos/export?desde=2026-08-01&hasta=2026-08-31`
- **THEN** el sistema SHALL devolver un Excel con todos los `CierreTurno` del rango indicado, una fila por turno cerrado

#### Scenario: Export sin filtro de fechas devuelve los últimos 30 días
- **WHEN** un ADMIN llama a `GET /api/v1/reporting/turnos/export` sin parámetros
- **THEN** el sistema SHALL devolver los turnos cerrados de los últimos 30 días

---

### Requirement: Datos de series temporales para gráficas
El sistema SHALL exponer `GET /api/v1/reporting/series` [ADMIN, SUPER_ADMIN] con parámetros `?tipo=INGRESOS_ALQUILER|CUOTAS_RECAUDADAS|MOROSOS_ACUMULADOS&meses=6` que devuelva una serie de datos mensuales para renderizar gráficas de tendencia en el frontend. Cada punto de la serie incluirá `periodo` (YYYY-MM) e `importe` (decimal) o `cantidad` (int) según el tipo.

#### Scenario: ADMIN solicita serie de ingresos de alquiler de los últimos 6 meses
- **WHEN** un ADMIN llama a `GET /api/v1/reporting/series?tipo=INGRESOS_ALQUILER&meses=6`
- **THEN** el sistema SHALL devolver un array de 6 objetos `{ "periodo": "YYYY-MM", "importe": decimal }` ordenados cronológicamente ASC

#### Scenario: ADMIN solicita serie de morosos acumulados
- **WHEN** un ADMIN llama a `GET /api/v1/reporting/series?tipo=MOROSOS_ACUMULADOS&meses=3`
- **THEN** el sistema SHALL devolver un array con el número acumulado de pagos en estado MOROSO por mes

#### Scenario: Tipo de serie no válido devuelve 422
- **WHEN** un ADMIN llama a `GET /api/v1/reporting/series?tipo=INVENTADO`
- **THEN** el sistema SHALL devolver HTTP 422 con mensaje de error indicando los tipos válidos
