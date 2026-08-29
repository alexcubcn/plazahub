## ADDED Requirements

### Requirement: Gestión de categorías de gasto
El sistema SHALL permitir a ADMIN crear, listar, renombrar y archivar `CategoriaGasto` scoped por parking mediante los endpoints `GET /api/v1/comunidad/gastos/categorias` y `POST /api/v1/comunidad/gastos/categorias`. Cada categoría tiene: `nombre` (string, max 100, único por parking), `descripcion` (string?, max 500), `activa` (bool, default true). Al archivar una categoría (`PATCH /api/v1/comunidad/gastos/categorias/{id}` con `{ "activa": false }`), los gastos ya registrados en esa categoría se conservan; solo se impide crear nuevos gastos con ella. Solo ADMIN puede gestionar categorías; GESTOR solo puede consultar.

#### Scenario: ADMIN crea una categoría de gasto
- **WHEN** un ADMIN llama a `POST /api/v1/comunidad/gastos/categorias` con `{ "nombre": "Electricidad" }`
- **THEN** el sistema SHALL crear la categoría con `activa = true` y devolver HTTP 201 con el id generado

#### Scenario: Nombre duplicado en el mismo parking devuelve 422
- **WHEN** un ADMIN intenta crear una categoría con un nombre ya existente en el parking
- **THEN** el sistema SHALL devolver HTTP 422 indicando que el nombre ya está en uso

#### Scenario: ADMIN archiva una categoría
- **WHEN** un ADMIN llama a `PATCH /api/v1/comunidad/gastos/categorias/{id}` con `{ "activa": false }`
- **THEN** el sistema SHALL marcar la categoría como inactiva y devolver HTTP 200; los gastos existentes referenciando esa categoría no se modifican

#### Scenario: ADMIN lista las categorías activas
- **WHEN** un ADMIN llama a `GET /api/v1/comunidad/gastos/categorias`
- **THEN** el sistema SHALL devolver todas las categorías del parking (activas e inactivas) ordenadas por nombre ASC

#### Scenario: Rol no autorizado recibe 403
- **WHEN** un PROPIETARIO o INQUILINO intenta crear o modificar categorías
- **THEN** el sistema SHALL devolver HTTP 403

---

### Requirement: Registro y gestión de gastos de la comunidad
El sistema SHALL permitir a ADMIN y GESTOR registrar gastos mediante `POST /api/v1/comunidad/gastos` con los campos: `categoriaId` (Guid, obligatorio — referencia a una `CategoriaGasto` activa del parking), `importe` (decimal > 0, obligatorio), `fecha` (DateTime UTC, obligatorio), `descripcion` (string, max 500, obligatorio), `proveedor` (string?, max 200), `esRecurrente` (bool, default false), `documentoUrl` (string?, max 2000 — enlace opcional a factura o documento externo). ADMIN puede editar (`PATCH`) y eliminar (`DELETE`) cualquier gasto. GESTOR puede editar solo gastos que él mismo creó.

#### Scenario: ADMIN registra un gasto de electricidad
- **WHEN** un ADMIN llama a `POST /api/v1/comunidad/gastos` con categoría "Electricidad", importe 320.50, fecha y descripción válidos
- **THEN** el sistema SHALL crear el gasto y devolver HTTP 201 con el gasto completo incluyendo el nombre de la categoría

#### Scenario: Categoría inactiva o de otro parking rechazada
- **WHEN** se intenta crear un gasto referenciando una `CategoriaGasto` inactiva o de otro parking
- **THEN** el sistema SHALL devolver HTTP 422 indicando que la categoría no es válida

#### Scenario: ADMIN lista gastos con filtros
- **WHEN** un ADMIN llama a `GET /api/v1/comunidad/gastos?desde=2026-01-01&hasta=2026-08-31&categoriaId={id}`
- **THEN** el sistema SHALL devolver los gastos del parking en el rango de fechas indicado, filtrados por categoría si se especifica, ordenados por fecha DESC

#### Scenario: GESTOR no puede eliminar gastos de otro GESTOR
- **WHEN** un GESTOR intenta llamar a `DELETE /api/v1/comunidad/gastos/{id}` de un gasto registrado por otro usuario
- **THEN** el sistema SHALL devolver HTTP 403

---

### Requirement: Resumen de gastos por categoría
El sistema SHALL exponer `GET /api/v1/comunidad/gastos/resumen` [ADMIN, SUPER_ADMIN] con parámetros opcionales `?desde=YYYY-MM-DD&hasta=YYYY-MM-DD` que devuelva el total de gastos agrupado por categoría en el rango de fechas indicado (o el mes actual si no se especifica). La respuesta incluirá: `totalGastos` (decimal — suma de todos los gastos del periodo), `porCategoria` (array de `{ categoriaId, nombre, total, porcentaje }`).

#### Scenario: ADMIN consulta el resumen de gastos del mes actual
- **WHEN** un ADMIN llama a `GET /api/v1/comunidad/gastos/resumen` sin parámetros
- **THEN** el sistema SHALL devolver los gastos del mes en curso agrupados por categoría, con `totalGastos` y desglose `porCategoria` con porcentajes calculados sobre el total

#### Scenario: Sin gastos en el periodo devuelve totales en cero
- **WHEN** no hay gastos registrados en el periodo solicitado
- **THEN** el sistema SHALL devolver `totalGastos: 0` y `porCategoria: []`

---

### Requirement: Exportación de gastos a Excel
El sistema SHALL exponer `GET /api/v1/comunidad/gastos/export` [ADMIN, SUPER_ADMIN] con parámetros opcionales `?desde=YYYY-MM-DD&hasta=YYYY-MM-DD&categoriaId=` que genere un fichero `.xlsx` con: fecha, categoría, descripción, proveedor, importe, recurrente (Sí/No), registrado por. El fichero SHALL incluir una fila de totales al final.

#### Scenario: ADMIN exporta todos los gastos del año
- **WHEN** un ADMIN llama a `GET /api/v1/comunidad/gastos/export?desde=2026-01-01&hasta=2026-12-31`
- **THEN** el sistema SHALL devolver un Excel con todos los gastos del periodo, con fila de total al final, `Content-Disposition: attachment; filename="gastos-{slug}-{fecha}.xlsx"`

#### Scenario: Sin gastos devuelve Excel con cabeceras y sin filas de datos
- **WHEN** no hay gastos en el periodo solicitado
- **THEN** el sistema SHALL devolver un Excel válido con solo las cabeceras de columna y la fila de total en cero
