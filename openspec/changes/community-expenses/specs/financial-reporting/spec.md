## MODIFIED Requirements

### Requirement: Resumen financiero del parking
El sistema SHALL exponer `GET /api/v1/reporting/financiero` [ADMIN, SUPER_ADMIN] que devuelva un resumen financiero del parking resuelto por tenant con los siguientes datos agregados: ingresos totales de alquiler del mes actual (suma de `PagoAlquiler` en estado ENTREGADO_PROPIETARIO o CONFIRMADO), total recaudado de cuotas de comunidad del mes actual (suma de `PagoComunidad` en estado PAGADA), número y total adeudado por morosos (pagos en estado MOROSO), número de contratos activos, IBAN de la comunidad si está configurado, total de gastos de la comunidad del mes actual (suma de `GastoComunidad` del mes en curso), y saldo estimado del fondo (cuotas recaudadas del mes − gastos del mes).

#### Scenario: ADMIN consulta el resumen financiero del mes actual
- **WHEN** un ADMIN llama a `GET /api/v1/reporting/financiero`
- **THEN** el sistema SHALL devolver HTTP 200 con: `ingresosAlquilerMesActual` (decimal), `cuotasRecaudadasMesActual` (decimal), `totalMorosos` (int), `importeMorosos` (decimal), `contratosActivos` (int), `ibanComunidad` (string?), `totalGastosMesActual` (decimal), `saldoFondoMesActual` (decimal — cuotasRecaudadasMesActual − totalGastosMesActual)

#### Scenario: SUPER_ADMIN ve datos filtrados por tenant
- **WHEN** un SUPER_ADMIN llama a `GET /api/v1/reporting/financiero` con Host: barcelona.plazahub.com
- **THEN** el sistema SHALL devolver únicamente datos del parking barcelona, no datos globales de todos los parkings

#### Scenario: Rol no autorizado recibe 403
- **WHEN** un PROPIETARIO o GESTOR llama a `GET /api/v1/reporting/financiero`
- **THEN** el sistema SHALL devolver HTTP 403
