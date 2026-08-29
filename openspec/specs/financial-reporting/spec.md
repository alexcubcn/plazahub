# Spec: Financial Reporting

**Purpose**: API endpoints que exponen resumen financiero del parking y exportaciones Excel de datos económicos (morosos, pagos de alquiler, cuotas de comunidad).

---

## Requirements

### Requirement: Resumen financiero del parking
El sistema SHALL exponer `GET /api/v1/reporting/financiero` [ADMIN, SUPER_ADMIN] que devuelva un resumen financiero del parking resuelto por tenant con los siguientes datos agregados: ingresos totales de alquiler del mes actual (suma de `PagoAlquiler` en estado ENTREGADO_PROPIETARIO o CONFIRMADO), total recaudado de cuotas de comunidad del mes actual (suma de `PagoComunidad` en estado PAGADA), número y total adeudado por morosos (pagos en estado MOROSO), número de contratos activos, IBAN de la comunidad si está configurado, total de gastos de la comunidad del mes actual (suma de `GastoComunidad` del mes en curso), y saldo estimado del fondo (cuotas recaudadas del mes − gastos del mes).

#### Scenario: ADMIN consulta el resumen financiero del mes actual
- **WHEN** un ADMIN llama a `GET /api/v1/reporting/financiero`
- **THEN** el sistema SHALL devolver HTTP 200 con: `ingresosAlquilerMesActual` (decimal), `cuotasRecaudadasMesActual` (decimal), `totalMorosos` (int), `importeMorosos` (decimal), `contratosActivos` (int), `ibanComunidad` (string?)

#### Scenario: SUPER_ADMIN ve datos filtrados por tenant
- **WHEN** un SUPER_ADMIN llama a `GET /api/v1/reporting/financiero` con Host: barcelona.plazahub.com
- **THEN** el sistema SHALL devolver únicamente datos del parking barcelona, no datos globales de todos los parkings

#### Scenario: Rol no autorizado recibe 403
- **WHEN** un PROPIETARIO o GESTOR llama a `GET /api/v1/reporting/financiero`
- **THEN** el sistema SHALL devolver HTTP 403

---

### Requirement: Listado de morosos exportable a Excel
El sistema SHALL exponer `GET /api/v1/reporting/morosos/export` [ADMIN, SUPER_ADMIN] que genere y devuelva un fichero `.xlsx` con el listado completo de propietarios morosos del parking: nombre completo, NIF, email, teléfono, concepto, importe, fecha de vencimiento y días de mora. El fichero SHALL incluir una cabecera con el nombre del parking y la fecha de generación.

#### Scenario: ADMIN descarga Excel de morosos
- **WHEN** un ADMIN llama a `GET /api/v1/reporting/morosos/export`
- **THEN** el sistema SHALL devolver HTTP 200 con `Content-Type: application/vnd.openxmlformats-officedocument.spreadsheetml.sheet`, `Content-Disposition: attachment; filename="morosos-{slug}-{fecha}.xlsx"` y el contenido del fichero Excel con una fila por pago moroso

#### Scenario: Sin morosos devuelve Excel vacío con cabecera
- **WHEN** no hay pagos en estado MOROSO en el parking y un ADMIN descarga el export
- **THEN** el sistema SHALL devolver un fichero Excel válido con solo las cabeceras de columna y sin filas de datos

---

### Requirement: Listado de pagos de alquiler exportable a Excel
El sistema SHALL exponer `GET /api/v1/reporting/pagos-alquiler/export` [ADMIN, SUPER_ADMIN] con parámetros opcionales `?mes=YYYY-MM&estado=` que genere un fichero `.xlsx` con: número de plaza, nombre propietario, nombre inquilino, periodo, importe, método de pago, estado, fecha de pago.

#### Scenario: ADMIN exporta pagos de alquiler de un mes concreto
- **WHEN** un ADMIN llama a `GET /api/v1/reporting/pagos-alquiler/export?mes=2026-08`
- **THEN** el sistema SHALL devolver un Excel con los pagos de alquiler del periodo 2026-08, una fila por pago

#### Scenario: Export sin filtros devuelve todos los pagos del parking
- **WHEN** un ADMIN llama a `GET /api/v1/reporting/pagos-alquiler/export` sin parámetros
- **THEN** el sistema SHALL devolver todos los `PagoAlquiler` del parking ordenados por periodo DESC

---

### Requirement: Listado de cuotas de comunidad exportable a Excel
El sistema SHALL exponer `GET /api/v1/reporting/cuotas/export` [ADMIN, SUPER_ADMIN] con parámetros opcionales `?conceptoId=&estado=` que genere un fichero `.xlsx` con: propietario, NIF, concepto, periodo, importe, estado, fecha de pago.

#### Scenario: ADMIN exporta cuotas de un concepto concreto
- **WHEN** un ADMIN llama a `GET /api/v1/reporting/cuotas/export?conceptoId={id}`
- **THEN** el sistema SHALL devolver un Excel con todos los `PagoComunidad` del concepto indicado

#### Scenario: ADMIN exporta solo morosos de comunidad
- **WHEN** un ADMIN llama a `GET /api/v1/reporting/cuotas/export?estado=MOROSO`
- **THEN** el sistema SHALL devolver un Excel con únicamente los pagos en estado MOROSO del parking
