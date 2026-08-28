## Why

El sistema registra cuotas y derramas que se cobran a los propietarios, pero no los gastos reales en los que incurre la comunidad (luz, reparaciones, seguros, mantenimiento recurrente). Sin ese registro, el ADMIN no puede ver el balance real del fondo comunitario ni exportar un informe de gastos para contabilidad externa. Las categorías de gasto varían por parking (un parking con ascensor tiene gastos de mantenimiento de ascensor; otro no), por lo que deben ser configurables por el propio ADMIN.

## What Changes

- **Nueva entidad `CategoriaGasto`**: nombre, descripción opcional, activa/inactiva. Configurable por ADMIN. Scoped por parking.
- **Nueva entidad `GastoComunidad`**: importe, fecha, descripción, proveedor opcional, recurrente (bool), referencia a `CategoriaGasto`. Creado y gestionado por ADMIN y GESTOR.
- **Nuevos endpoints CRUD**:
  - `GET/POST /api/v1/comunidad/gastos/categorias` — gestión de categorías
  - `PATCH /api/v1/comunidad/gastos/categorias/{id}` — renombrar / archivar categoría
  - `GET/POST /api/v1/comunidad/gastos` — listado y registro de gastos
  - `PATCH/DELETE /api/v1/comunidad/gastos/{id}` — editar o eliminar gasto
- **Nuevo endpoint de resumen**: `GET /api/v1/comunidad/gastos/resumen` — total de gastos por categoría en un rango de fechas, para integrar en el reporting-dashboard.
- **Exportación Excel**: `GET /api/v1/comunidad/gastos/export?desde=&hasta=` — listado de gastos filtrable por periodo.
- **Frontend Angular**:
  - Nueva sección en `/admin/configuracion` para gestionar categorías de gasto.
  - Nueva sección en `/admin/gastos` para registrar y listar gastos, con filtros por categoría y fecha.
  - Integración en el dashboard de admin: tarjeta KPI de gastos del mes y gráfica de distribución por categoría.

## Capabilities

### New Capabilities

- `community-expenses`: gestión de gastos de la comunidad con categorías configurables por parking, CRUD de gastos, resumen financiero y exportación Excel.

### Modified Capabilities

- `financial-reporting`: añadir `totalGastosMes` y `saldoFondoMes` (cuotas recaudadas − gastos del mes) al resumen financiero existente.
- `reporting-ui`: añadir tarjeta KPI de gastos del mes y gráfica de distribución de gastos por categoría en el dashboard de admin.

## Impact

- **Backend**: 2 nuevas entidades (`CategoriaGasto`, `GastoComunidad`), nueva migración EF Core, nuevos endpoints en `ComunidadController` o controlador dedicado `GastosComunidadController`.
- **Frontend**: nuevas rutas `/admin/gastos` y ampliación de `/admin/configuracion`; actualización de `ReportingService` y `DashboardComponent` para incluir gastos.
- **ExcelExportService**: nuevo método `ExportGastosAsync`.
- **No hay impacto en roles**: ADMIN y GESTOR crean gastos; PROPIETARIO e INQUILINO no tienen acceso.
- **Sin migraciones destructivas**: las entidades nuevas son aditivas.
