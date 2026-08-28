## MODIFIED Requirements

### Requirement: Dashboard de administración con gráficas
El sistema SHALL proveer una vista Angular en la ruta `/admin/dashboard` accesible para ADMIN y SUPER_ADMIN con las siguientes secciones: (1) tarjetas KPI (ingresos del mes, cuotas recaudadas, nº morosos, % ocupación, gastos del mes, saldo del fondo), (2) gráfica de barras de ingresos de alquiler por mes (últimos 6 meses), (3) gráfica de tarta de distribución de estados de pago de comunidad (PENDIENTE / PAGADA / MOROSO), (4) gráfica de tarta de ocupación de plazas por estado, (5) tabla resumen de los últimos 5 turnos cerrados, (6) gráfica de tarta de distribución de gastos por categoría del mes actual. Las gráficas se renderizan con Chart.js via ng2-charts.

#### Scenario: ADMIN accede al dashboard y ve las KPIs del mes actual
- **WHEN** un ADMIN navega a `/admin/dashboard`
- **THEN** el sistema SHALL mostrar tarjetas KPI con los datos del mes actual obtenidos de `GET /api/v1/reporting/financiero` y `GET /api/v1/reporting/ocupacion`, incluyendo `totalGastosMesActual` y `saldoFondoMesActual`

#### Scenario: Dashboard muestra gráfica de gastos por categoría
- **WHEN** el dashboard carga correctamente y existen gastos registrados en el mes
- **THEN** el sistema SHALL renderizar una gráfica de tarta con datos de `GET /api/v1/comunidad/gastos/resumen`, mostrando cada categoría con su porcentaje sobre el total de gastos del mes

#### Scenario: Dashboard sin gastos registrados no muestra la gráfica de gastos
- **WHEN** no hay gastos registrados en el mes actual
- **THEN** el sistema SHALL mostrar un mensaje "Sin gastos registrados este mes" en lugar de la gráfica

#### Scenario: Dashboard muestra gráfica de ingresos de los últimos 6 meses
- **WHEN** el dashboard carga correctamente
- **THEN** el sistema SHALL renderizar una gráfica de barras con datos de `GET /api/v1/reporting/series?tipo=INGRESOS_ALQUILER&meses=6`

#### Scenario: Rol no autorizado redirigido desde el dashboard
- **WHEN** un PROPIETARIO o INQUILINO intenta acceder a `/admin/dashboard`
- **THEN** el sistema SHALL redirigir a la ruta de inicio de su portal correspondiente

## ADDED Requirements

### Requirement: Vista de gastos de la comunidad en el portal admin
El sistema SHALL proveer una vista Angular en la ruta `/admin/gastos` [ADMIN, GESTOR] con: (1) listado de gastos del parking con filtros por categoría y rango de fechas, (2) formulario inline para registrar un nuevo gasto (categoría, importe, fecha, descripción, proveedor, recurrente), (3) botón de exportación Excel del listado filtrado actual.

#### Scenario: ADMIN accede a la lista de gastos
- **WHEN** un ADMIN navega a `/admin/gastos`
- **THEN** el sistema SHALL mostrar todos los gastos del parking ordenados por fecha DESC, con columnas: fecha, categoría, descripción, proveedor, importe, recurrente

#### Scenario: ADMIN registra un nuevo gasto desde el formulario inline
- **WHEN** un ADMIN completa el formulario y envía un gasto válido
- **THEN** el sistema SHALL llamar a `POST /api/v1/comunidad/gastos`, añadir el gasto al listado sin recargar la página y mostrar confirmación

#### Scenario: ADMIN exporta los gastos filtrados a Excel
- **WHEN** un ADMIN hace clic en "Exportar Excel" con filtros activos de fechas o categoría
- **THEN** el navegador SHALL descargar el fichero Excel generado por `GET /api/v1/comunidad/gastos/export` con los mismos parámetros de filtro

### Requirement: Gestión de categorías de gasto en la configuración del admin
El sistema SHALL proveer una sección en `/admin/configuracion` para que ADMIN gestione las `CategoriaGasto` del parking: listar categorías, crear nuevas, renombrar existentes y archivar las que ya no se usen.

#### Scenario: ADMIN crea una nueva categoría desde configuración
- **WHEN** un ADMIN introduce un nombre y pulsa "Añadir" en la sección de categorías de gasto
- **THEN** el sistema SHALL llamar a `POST /api/v1/comunidad/gastos/categorias` y mostrar la nueva categoría en el listado

#### Scenario: ADMIN archiva una categoría desde configuración
- **WHEN** un ADMIN pulsa el botón de archivar junto a una categoría activa
- **THEN** el sistema SHALL llamar a `PATCH /api/v1/comunidad/gastos/categorias/{id}` con `{ "activa": false }` y mostrar la categoría como inactiva en el listado
