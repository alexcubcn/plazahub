## 1. Dominio y migración

- [x] 1.1 Crear entidad `CategoriaGasto` en `ParkingHub.Domain/Community/`: `Id` (Guid), `ParkingId` (Guid), `Nombre` (string), `Descripcion` (string?), `Activa` (bool, default true), `CreatedAt`, `UpdatedAt`
- [x] 1.2 Crear entidad `GastoComunidad` en `ParkingHub.Domain/Community/`: `Id` (Guid), `ParkingId` (Guid), `CategoriaId` (Guid), `Importe` (decimal), `Fecha` (DateTime UTC), `Descripcion` (string), `Proveedor` (string?), `EsRecurrente` (bool), `DocumentoUrl` (string?), `CreadoPorId` (string?, FK → ApplicationUser ON DELETE SET NULL), `CreatedAt`, `UpdatedAt`
- [x] 1.3 Añadir configuraciones EF Core (`CategoriaGastoConfiguration`, `GastoComunidadConfiguration`) con índice único en `(ParkingId, Nombre)` para categorías
- [x] 1.4 Registrar `DbSet<CategoriaGasto>` y `DbSet<GastoComunidad>` en `AppDbContext`
- [x] 1.5 Crear y aplicar migración EF Core `AddCommunityExpenses`

## 2. DTOs y contratos

- [x] 2.1 Crear `GastosDtos.cs` en `ParkingHub.Application/Contracts/` con: `CategoriaGastoResponse`, `CreateCategoriaRequest`, `UpdateCategoriaRequest`, `GastoComunidadResponse`, `CreateGastoRequest`, `UpdateGastoRequest`, `ResumenGastosResponse` (totalGastos, porCategoria[])
- [x] 2.2 Ampliar `ResumenFinancieroResponse` con `TotalGastosMesActual` (decimal) y `SaldoFondoMesActual` (decimal)

## 3. Backend — GastosComunidadController

- [x] 3.1 `GET /api/v1/comunidad/gastos/categorias` [ADMIN, GESTOR] — lista todas las categorías del parking (activas e inactivas), ordenadas por nombre ASC
- [x] 3.2 `POST /api/v1/comunidad/gastos/categorias` [ADMIN] — crea categoría; 422 si nombre duplicado en el parking
- [x] 3.3 `PATCH /api/v1/comunidad/gastos/categorias/{id}` [ADMIN] — actualiza nombre y/o archiva (`activa = false`); 404 si no existe en el parking
- [x] 3.4 `GET /api/v1/comunidad/gastos` [ADMIN, GESTOR] — lista gastos con filtros `?desde=&hasta=&categoriaId=`, ordenados por fecha DESC
- [x] 3.5 `POST /api/v1/comunidad/gastos` [ADMIN, GESTOR] — registra gasto; valida que `categoriaId` sea activa y del mismo parking; guarda `CreadoPorId = user.Id`
- [x] 3.6 `PATCH /api/v1/comunidad/gastos/{id}` [ADMIN, GESTOR] — edita gasto; GESTOR solo puede editar los suyos (403 si `CreadoPorId != user.Id`)
- [x] 3.7 `DELETE /api/v1/comunidad/gastos/{id}` [ADMIN, GESTOR] — elimina gasto; misma restricción de autoría para GESTOR
- [x] 3.8 `GET /api/v1/comunidad/gastos/resumen` [ADMIN, SUPER_ADMIN] — total y desglose por categoría; sin parámetros usa el mes actual
- [x] 3.9 `GET /api/v1/comunidad/gastos/export` [ADMIN, SUPER_ADMIN] — Excel de gastos filtrable por `?desde=&hasta=&categoriaId=`

## 4. Backend — Ampliar ReportingService y ExcelExportService

- [x] 4.1 Actualizar `ReportingService.GetResumenFinancieroAsync` para calcular `totalGastosMesActual` (suma de `GastoComunidad` del mes en curso del parking) y `saldoFondoMesActual`
- [x] 4.2 Añadir `ExcelExportService.ExportGastosAsync(parkingId, desde, hasta, categoriaId?)` que genere el Excel de gastos con fila de total al final

## 5. Frontend — Categorías en configuración

- [x] 5.1 Ampliar `admin.service.ts` con métodos: `getCategorias()`, `createCategoria()`, `updateCategoria()`
- [x] 5.2 Añadir sección "Categorías de gasto" en `configuracion.component.ts`: listado de categorías con chip activa/inactiva, campo inline para crear nueva, botón de archivar por fila

## 6. Frontend — Vista de gastos `/admin/gastos`

- [x] 6.1 Crear `gastos.component.ts` con: listado de gastos (tabla con fecha, categoría, descripción, proveedor, importe, recurrente), formulario inline de creación con los campos del spec, filtros por categoría y rango de fechas, botón "Exportar Excel"
- [x] 6.2 Añadir ruta `/admin/gastos` en `admin.routes.ts`
- [x] 6.3 Añadir enlace "Gastos" en el sidenav de `admin-shell.ts`

## 7. Frontend — Dashboard

- [x] 7.1 Actualizar `ReportingService` Angular para extraer `totalGastosMesActual` y `saldoFondoMesActual` del endpoint `/reporting/financiero`
- [x] 7.2 Añadir llamada a `GET /api/v1/comunidad/gastos/resumen` en `DashboardComponent.ngOnInit`
- [x] 7.3 Añadir tarjetas KPI: "Gastos del mes" y "Saldo del fondo" (con color de alerta si saldo negativo)
- [x] 7.4 Añadir gráfica de tarta de gastos por categoría; si no hay gastos, mostrar mensaje "Sin gastos registrados este mes"
- [x] 7.5 Añadir botón "Exportar gastos" en la sección de exportaciones Excel del dashboard

## 8. Tests de integración

- [x] 8.1 Test: `POST /api/v1/comunidad/gastos/categorias` crea categoría correctamente (ADMIN)
- [x] 8.2 Test: nombre duplicado en el mismo parking devuelve 422
- [x] 8.3 Test: `POST /api/v1/comunidad/gastos` registra gasto con categoría válida
- [x] 8.4 Test: `DELETE /api/v1/comunidad/gastos/{id}` con GESTOR no autor devuelve 403
- [x] 8.5 Test: `GET /api/v1/comunidad/gastos/resumen` devuelve totales agrupados correctamente
- [x] 8.6 Test: `GET /api/v1/reporting/financiero` incluye `totalGastosMesActual` y `saldoFondoMesActual`

## 9. Verificación en navegador

- [x] 9.1 `./scripts/dev-up.sh` — API y Angular arrancan sin errores de compilación
- [x] 9.2 Crear categorías desde `/admin/configuracion` y verificar listado
- [x] 9.3 Registrar gastos en `/admin/gastos` con distintas categorías, filtrar y exportar Excel
- [x] 9.4 Verificar dashboard: KPIs de gastos y saldo, gráfica de tarta de gastos por categoría

## 10. Correcciones e integridad financiera (post-verificación)

- [x] 10.1 Bug fix: tabla de gastos nunca renderizaba datos por uso incorrecto de `*matFooterRowDef` — fila de total movida fuera del `mat-table`
- [x] 10.2 Bloqueo de periodo: `PATCH` y `DELETE /comunidad/gastos/{id}` devuelven 422 si el gasto no pertenece al mes en curso
- [x] 10.3 Edición de gastos del mes en curso: botón editar en tabla, formulario compartido crear/editar, `updateGasto()` en `AdminService`
- [x] 10.4 Candado visual en tabla para gastos de meses anteriores (sin botones de acción)
