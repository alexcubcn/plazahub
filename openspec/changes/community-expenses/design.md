## Context

El sistema tiene ya `ConceptoComunidad` (cuotas/derramas) y `PagoComunidad` (el lado de cobros a propietarios), pero ninguna entidad para registrar los gastos reales de la comunidad. Este change añade `CategoriaGasto` y `GastoComunidad` como entidades aditivas sin modificar las existentes, y extiende el resumen financiero y el dashboard con la vista de gastos.

El dominio es sencillo: un gasto pertenece a una categoría, y una categoría pertenece a un parking. No hay flujo de estados en los gastos (no son pagos, son registros contables).

## Goals / Non-Goals

**Goals:**
- Entidades `CategoriaGasto` y `GastoComunidad` con migración EF Core
- CRUD completo de categorías (ADMIN) y gastos (ADMIN + GESTOR)
- Resumen de gastos por categoría en `GET /api/v1/comunidad/gastos/resumen`
- Exportación Excel via `ExcelExportService`
- Ampliar `ResumenFinancieroResponse` con `totalGastosMesActual` y `saldoFondoMesActual`
- Vista Angular `/admin/gastos` con listado, formulario inline y exportación
- Sección de categorías en `/admin/configuracion`
- Gráfica de tarta de gastos por categoría en el dashboard

**Non-Goals:**
- Adjuntar ficheros de factura directamente en el sistema (solo `documentoUrl` como enlace externo)
- Flujo de aprobación de gastos (el registro es directo, sin estados)
- Gestión contable completa (libro mayor, asientos, IVA desglosado)
- Presupuesto anual de gastos vs. real

## Decisions

### 1. `CategoriaGasto` como entidad con soft-delete (`Activa`)

En lugar de borrado físico, las categorías se archivan (`Activa = false`). Esto preserva la integridad referencial: los gastos históricos conservan su categoría sin huérfanos. Los `GastoComunidad` existentes no se tocan al archivar la categoría.

**Alternativa descartada**: enum fijo de categorías. No cumple el requisito de configurabilidad por admin.

### 2. Controlador dedicado `GastosComunidadController`

Los endpoints de gastos (`/api/v1/comunidad/gastos/*`) van en un controlador separado del `ComunidadController` existente para mantener cohesión y no inflar ese controlador que ya gestiona conceptos, pagos y morosos.

### 3. `GastoComunidad.CreadoPorId` para control de edición del GESTOR

El campo `CreadoPorId` (string, FK a `ApplicationUser.Id`) permite al backend validar que un GESTOR solo puede editar/eliminar sus propios gastos. ADMIN puede editar cualquiera. La validación ocurre en el endpoint `PATCH` / `DELETE`.

### 4. `saldoFondoMesActual` = cuotas recaudadas − gastos del mes

Es un indicador estimado (no contable). No contempla fondos de meses anteriores ni pagos pendientes. Se documenta como estimación en la respuesta para evitar confusión con un balance contable real.

### 5. Frontend: formulario inline en `/admin/gastos`, categorías en `/admin/configuracion`

Separar la gestión de categorías (infrecuente, de configuración) de la operativa diaria de gastos (frecuente). El formulario de registro de gasto es inline en el listado para agilizar el flujo, igual que el formulario de creación de parking en el superadmin.

### 6. Gráfica de gastos: solo si hay datos

Si `totalGastos === 0`, el dashboard muestra un mensaje vacío en lugar de una tarta vacía. Evita gráficas sin sentido visual.

## Risks / Trade-offs

- **`saldoFondoMesActual` puede ser negativo**: si los gastos del mes superan las cuotas recaudadas, el saldo es negativo. Es un dato válido que el ADMIN debe ver. Se mostrará con color de alerta en el KPI.
- **Consistencia de `CreadoPorId`**: si se borra un usuario del sistema, `CreadoPorId` apunta a un usuario inexistente. Mitigación: FK nullable con `ON DELETE SET NULL` para no perder el gasto.
- **Excel de gastos con muchas filas**: generación en memoria con ClosedXML, igual que los demás exports. Sin problema para el volumen esperado en MVP.

## Migration Plan

1. Migración EF Core: crear tablas `categorias_gasto` y `gastos_comunidad`
2. Registrar servicios en DI
3. Backend: endpoints de categorías → endpoints de gastos → resumen → export → ampliar financiero
4. Frontend: sección categorías en configuración → vista gastos → dashboard
5. Verificación en navegador
