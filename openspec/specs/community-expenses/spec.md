# Spec: Community Expenses

**Purpose**: Gestión de gastos de la comunidad de propietarios de un parking: categorías configurables por ADMIN, registro de gastos por ADMIN/GESTOR, resumen agregado por categoría y exportación a Excel. Los gastos de meses pasados son inmutables (solo lectura); edición y borrado solo permitidos en el mes en curso.

---

## Requirements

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

#### Scenario: ADMIN lista las categorías
- **WHEN** un ADMIN llama a `GET /api/v1/comunidad/gastos/categorias`
- **THEN** el sistema SHALL devolver todas las categorías del parking (activas e inactivas) ordenadas por nombre ASC

#### Scenario: Rol no autorizado recibe 403
- **WHEN** un PROPIETARIO o INQUILINO intenta crear o modificar categorías
- **THEN** el sistema SHALL devolver HTTP 403

---

### Requirement: Registro y gestión de gastos de la comunidad
El sistema SHALL permitir a ADMIN y GESTOR registrar gastos mediante `POST /api/v1/comunidad/gastos` con los campos: `categoriaId` (Guid, obligatorio — referencia a una `CategoriaGasto` activa del parking), `importe` (decimal > 0, obligatorio), `fecha` (DateTime UTC, obligatorio), `descripcion` (string, max 500, obligatorio), `proveedor` (string?, max 200), `esRecurrente` (bool, default false), `documentoUrl` (string?, max 2000). ADMIN puede editar (`PATCH`) y eliminar (`DELETE`) cualquier gasto del mes en curso. GESTOR puede editar solo gastos que él mismo creó, también del mes en curso. Los gastos de meses anteriores son inmutables: `PATCH` y `DELETE` devuelven 422.

#### Scenario: ADMIN registra un gasto
- **WHEN** un ADMIN llama a `POST /api/v1/comunidad/gastos` con categoría activa, importe y fecha válidos
- **THEN** el sistema SHALL crear el gasto y devolver HTTP 201 con el gasto completo incluyendo nombre de categoría

#### Scenario: Categoría inactiva o de otro parking rechazada
- **WHEN** se intenta crear un gasto referenciando una `CategoriaGasto` inactiva o de otro parking
- **THEN** el sistema SHALL devolver HTTP 422

#### Scenario: GESTOR no puede editar ni eliminar gastos de otro usuario
- **WHEN** un GESTOR intenta `PATCH` o `DELETE` de un gasto cuyo `CreadoPorId` no es el suyo
- **THEN** el sistema SHALL devolver HTTP 403

#### Scenario: Modificación de gasto de mes pasado rechazada
- **WHEN** se intenta editar o eliminar un gasto cuya `fecha` no corresponde al mes y año actuales
- **THEN** el sistema SHALL devolver HTTP 422 indicando que el periodo está cerrado

---

### Requirement: Resumen de gastos por categoría
El sistema SHALL exponer `GET /api/v1/comunidad/gastos/resumen` [ADMIN, SUPER_ADMIN] con parámetros opcionales `?desde=&hasta=` que devuelva el total de gastos agrupado por categoría en el rango indicado (o el mes actual si no se especifica). Respuesta: `totalGastos` (decimal), `porCategoria` (array de `{ categoriaId, nombre, total, porcentaje }`).

#### Scenario: ADMIN consulta el resumen del mes actual
- **WHEN** un ADMIN llama a `GET /api/v1/comunidad/gastos/resumen` sin parámetros
- **THEN** el sistema SHALL devolver los gastos del mes en curso agrupados por categoría con porcentajes

#### Scenario: Sin gastos devuelve totales en cero
- **WHEN** no hay gastos en el periodo
- **THEN** el sistema SHALL devolver `totalGastos: 0` y `porCategoria: []`

---

### Requirement: Exportación de gastos a Excel
El sistema SHALL exponer `GET /api/v1/comunidad/gastos/export` [ADMIN, SUPER_ADMIN] con parámetros opcionales `?desde=&hasta=&categoriaId=` que genere un fichero `.xlsx` con: fecha, categoría, descripción, proveedor, importe, recurrente (Sí/No), registrado por. El fichero incluirá una fila de totales al final.

#### Scenario: ADMIN exporta gastos filtrados
- **WHEN** un ADMIN llama a `GET /api/v1/comunidad/gastos/export?desde=2026-01-01&hasta=2026-12-31`
- **THEN** el sistema SHALL devolver un Excel con los gastos del periodo y fila de total, `Content-Disposition: attachment; filename="gastos-{slug}-{fecha}.xlsx"`
