# Spec: Reporting UI

**Purpose**: Interfaz Angular del dashboard de administración con KPIs, gráficas de tendencia (Chart.js / ng2-charts) y botones de exportación a Excel.

---

## Requirements

### Requirement: Dashboard de administración con gráficas
El sistema SHALL proveer una vista Angular en la ruta `/admin/dashboard` accesible para ADMIN y SUPER_ADMIN con las siguientes secciones: (1) tarjetas KPI (ingresos del mes, cuotas recaudadas, nº morosos, % ocupación, gastos del mes, saldo del fondo), (2) gráfica de barras de ingresos de alquiler por mes (últimos 6 meses), (3) gráfica de tarta de distribución de estados de pago de comunidad (PENDIENTE / PAGADA / MOROSO), (4) gráfica de tarta de ocupación de plazas por estado, (5) tabla resumen de los últimos 5 turnos cerrados, (6) gráfica de tarta de distribución de gastos por categoría del mes actual. Las gráficas se renderizan con Chart.js via ng2-charts.

#### Scenario: ADMIN accede al dashboard y ve las KPIs del mes actual
- **WHEN** un ADMIN navega a `/admin/dashboard`
- **THEN** el sistema SHALL mostrar 4 tarjetas KPI con los datos del mes actual obtenidos de `GET /api/v1/reporting/financiero` y `GET /api/v1/reporting/ocupacion`

#### Scenario: Dashboard muestra gráfica de ingresos de los últimos 6 meses
- **WHEN** el dashboard carga correctamente
- **THEN** el sistema SHALL renderizar una gráfica de barras con datos de `GET /api/v1/reporting/series?tipo=INGRESOS_ALQUILER&meses=6`

#### Scenario: Rol no autorizado redirigido desde el dashboard
- **WHEN** un PROPIETARIO o INQUILINO intenta acceder a `/admin/dashboard`
- **THEN** el sistema SHALL redirigir a la ruta de inicio de su portal correspondiente

---

### Requirement: Botones de exportación a Excel desde el dashboard
El sistema SHALL incluir botones de descarga Excel en el dashboard para: listado de morosos, pagos de alquiler del mes actual, cuotas del mes actual, y turnos del mes actual. Al hacer clic, el navegador descargará directamente el fichero `.xlsx` generado por el backend.

#### Scenario: ADMIN descarga el Excel de morosos desde el dashboard
- **WHEN** un ADMIN hace clic en "Exportar morosos"
- **THEN** el navegador SHALL iniciar la descarga del fichero `morosos-{slug}-{fecha}.xlsx` obtenido de `GET /api/v1/reporting/morosos/export`

#### Scenario: Descarga en curso muestra indicador de carga
- **WHEN** el ADMIN hace clic en un botón de exportación mientras se genera el fichero
- **THEN** el sistema SHALL mostrar un spinner o indicador de progreso hasta que la descarga comience

---

### Requirement: Gráficas responsivas y accesibles
Las gráficas del dashboard SHALL ser responsivas (adaptarse a pantallas de escritorio y tablet) y SHALL incluir etiquetas ARIA descriptivas para cumplir mínimos de accesibilidad. Los colores usados SHALL seguir la paleta de design tokens de PlazaHub.

#### Scenario: Dashboard en tablet muestra gráficas adaptadas
- **WHEN** un ADMIN accede al dashboard desde una tablet (viewport 768px)
- **THEN** las gráficas SHALL redimensionarse correctamente sin desbordamiento horizontal

#### Scenario: Gráficas incluyen etiquetas de accesibilidad
- **WHEN** se renderiza cualquier gráfica Chart.js en el dashboard
- **THEN** el elemento canvas SHALL tener atributo `aria-label` descriptivo del contenido
