# Spec: community-finances

## Purpose

Gestión de finanzas de la comunidad de propietarios por parking: configuración de parámetros financieros, creación y seguimiento de conceptos de cuota y derrama, control de pagos por propietario, vista consolidada de morosos y generación automática de pagos periódicos con marcado de morosos por background service.

## Requirements

### Requirement: Configuración de la comunidad por parking
El sistema SHALL proveer una `ConfiguracionComunidad` por parking con parámetros: `DiasGraciaMoroso` (int, default 5 — días tras la fecha de vencimiento antes de marcar `MOROSO`), `IbanComunidad` (string?, max 34 caracteres — cuenta bancaria de la comunidad, visible solo para ADMIN y PROPIETARIO autenticado). ADMIN y SUPER_ADMIN pueden consultar y actualizar la configuración mediante `GET /api/v1/comunidad/configuracion` y `PUT /api/v1/comunidad/configuracion`. El sistema SHALL crear automáticamente una `ConfiguracionComunidad` con valores por defecto al crear un nuevo parking.

#### Scenario: ADMIN consulta la configuración de la comunidad
- **WHEN** un ADMIN llama a `GET /api/v1/comunidad/configuracion`
- **THEN** el sistema SHALL devolver `DiasGraciaMoroso` e `IbanComunidad` del parking resuelto por tenant, HTTP 200

#### Scenario: ADMIN actualiza los días de gracia
- **WHEN** un ADMIN llama a `PUT /api/v1/comunidad/configuracion` con `{ "diasGraciaMoroso": 10 }`
- **THEN** el sistema SHALL actualizar el valor y devolver HTTP 200 con la configuración actualizada

#### Scenario: PROPIETARIO no puede modificar la configuración
- **WHEN** un PROPIETARIO llama a `PUT /api/v1/comunidad/configuracion`
- **THEN** el sistema SHALL devolver HTTP 403

### Requirement: Gestión de conceptos de comunidad
El sistema SHALL permitir a ADMIN crear, consultar, activar e inactivar `ConceptoComunidad` mediante `POST /api/v1/comunidad/conceptos` y `GET /api/v1/comunidad/conceptos`. Campos requeridos al crear: `titulo` (string, max 200), `tipo` (CUOTA_PERIODICA|DERRAMA), `importe` (decimal > 0), `fechaInicio` (DateTime UTC). Campos opcionales: `descripcion` (string?, max 1000), `periodicidad` (MENSUAL|TRIMESTRAL|ANUAL — requerido si tipo = CUOTA_PERIODICA, ignorado si DERRAMA), `fechaFin` (DateTime UTC?, solo para CUOTA_PERIODICA con fin previsto). El concepto se crea con `Estado = ACTIVO`. Al crear un concepto `ACTIVO`, el sistema SHALL generar automáticamente un `PagoComunidad` para cada `PropietarioProfile` activo del parking con el importe del concepto y la `FechaVencimiento` calculada desde `FechaInicio` según la periodicidad.

#### Scenario: ADMIN crea una cuota periódica mensual
- **WHEN** un ADMIN llama a `POST /api/v1/comunidad/conceptos` con `tipo = CUOTA_PERIODICA`, `periodicidad = MENSUAL`, `importe = 50.00`, `fechaInicio = 2026-09-01`
- **THEN** el sistema SHALL crear el concepto con `Estado = ACTIVO` y generar un `PagoComunidad` en estado `PENDIENTE` por cada `PropietarioProfile` activo del parking, con `FechaVencimiento = 2026-09-30`, y devolver HTTP 201

#### Scenario: ADMIN crea una derrama extraordinaria
- **WHEN** un ADMIN llama a `POST /api/v1/comunidad/conceptos` con `tipo = DERRAMA`, `importe = 300.00`, `fechaInicio = 2026-10-01`
- **THEN** el sistema SHALL crear el concepto y generar un único `PagoComunidad` por propietario (sin periodicidad), con `FechaVencimiento = fechaInicio + 30 días`, y devolver HTTP 201

#### Scenario: CUOTA_PERIODICA sin periodicidad rechazada
- **WHEN** un ADMIN crea un concepto con `tipo = CUOTA_PERIODICA` sin indicar `periodicidad`
- **THEN** el sistema SHALL devolver HTTP 422 indicando que la periodicidad es obligatoria para cuotas periódicas

#### Scenario: ADMIN lista todos los conceptos del parking
- **WHEN** un ADMIN llama a `GET /api/v1/comunidad/conceptos`
- **THEN** el sistema SHALL devolver todos los `ConceptoComunidad` del parking con su estado, ordenados por `FechaInicio` DESC

#### Scenario: PROPIETARIO no puede crear conceptos
- **WHEN** un PROPIETARIO llama a `POST /api/v1/comunidad/conceptos`
- **THEN** el sistema SHALL devolver HTTP 403

### Requirement: Consulta y actualización de pagos de comunidad
El sistema SHALL exponer `GET /api/v1/comunidad/pagos` (`[Authorize]`) con filtrado por rol: ADMIN/SUPER_ADMIN ven todos los `PagoComunidad` del parking; PROPIETARIO ve únicamente los suyos. Filtros opcionales: `conceptoId`, `estado` (PENDIENTE|PAGADA|MOROSO), `propietarioId` (solo para ADMIN). ADMIN y GESTOR (si la plaza está delegada) pueden marcar un `PagoComunidad` como `PAGADA` mediante `PATCH /api/v1/comunidad/pagos/{id}/estado` con `{ "estado": "PAGADA" }`. Al marcar como `PAGADA` el sistema SHALL registrar `FechaPago = UTC now`.

#### Scenario: ADMIN lista todos los pagos pendientes del parking
- **WHEN** un ADMIN llama a `GET /api/v1/comunidad/pagos?estado=PENDIENTE`
- **THEN** el sistema SHALL devolver todos los `PagoComunidad` con `Estado = PENDIENTE` del parking, ordenados por `FechaVencimiento` ASC

#### Scenario: PROPIETARIO consulta sus propios pagos
- **WHEN** un PROPIETARIO llama a `GET /api/v1/comunidad/pagos`
- **THEN** el sistema SHALL devolver únicamente los `PagoComunidad` cuyo `PropietarioId` coincide con su `PropietarioProfile`

#### Scenario: ADMIN confirma pago de un propietario
- **WHEN** un ADMIN llama a `PATCH /api/v1/comunidad/pagos/{id}/estado` con `{ "estado": "PAGADA" }`
- **THEN** el sistema SHALL actualizar el estado a `PAGADA`, registrar `FechaPago = UTC now` y devolver HTTP 200

#### Scenario: Transición inválida desde PAGADA
- **WHEN** se intenta marcar como `PAGADA` un pago que ya está en `PAGADA`
- **THEN** el sistema SHALL devolver HTTP 422 indicando que la transición no está permitida

### Requirement: Vista consolidada de morosos
`GET /api/v1/comunidad/morosos` (`[Authorize(Roles = "ADMIN,SUPER_ADMIN")]`) SHALL devolver la lista de `PropietarioProfile` del parking que tienen al menos un `PagoComunidad` en estado `MOROSO`, incluyendo el total adeudado por propietario y el detalle de conceptos pendientes. El resultado SHALL ordenarse por total adeudado DESC.

#### Scenario: ADMIN consulta los morosos del parking
- **WHEN** un ADMIN llama a `GET /api/v1/comunidad/morosos`
- **THEN** el sistema SHALL devolver los propietarios con al menos un pago `MOROSO`, con total adeudado y detalle de conceptos, ordenados por importe total DESC

#### Scenario: Sin morosos devuelve lista vacía
- **WHEN** ningún propietario tiene pagos en estado `MOROSO`
- **THEN** el sistema SHALL devolver HTTP 200 con lista vacía

### Requirement: Generación automática de pagos periódicos
Un `BackgroundService` SHALL ejecutarse diariamente y generar el siguiente `PagoComunidad` para cada concepto `CUOTA_PERIODICA` activo cuando el periodo actual ha concluido. Para cada propietario activo: si no existe ya un `PagoComunidad` para el periodo siguiente (calculado según periodicidad), SHALL crear uno con `Estado = PENDIENTE` y `FechaVencimiento` al final del nuevo periodo. Conceptos con `FechaFin` ya superada no generan más pagos.

#### Scenario: Generación de cuota mensual al inicio del nuevo mes
- **WHEN** el BackgroundService se ejecuta el primer día de septiembre y existe un concepto `CUOTA_PERIODICA MENSUAL` activo sin `PagoComunidad` para septiembre
- **THEN** el sistema SHALL crear un `PagoComunidad` en `PENDIENTE` por cada propietario activo con `FechaVencimiento = 2026-09-30`

#### Scenario: No duplica pagos ya existentes
- **WHEN** el BackgroundService se ejecuta y ya existe un `PagoComunidad` para el periodo calculado
- **THEN** el sistema SHALL NO crear un duplicado — operación idempotente

#### Scenario: Concepto con FechaFin superada no genera más pagos
- **WHEN** un concepto `CUOTA_PERIODICA` tiene `FechaFin = 2026-08-31` y el BackgroundService se ejecuta en septiembre
- **THEN** el sistema SHALL NO generar pagos adicionales para ese concepto

### Requirement: Marcado automático de morosos
El mismo `BackgroundService` diario SHALL revisar todos los `PagoComunidad` en estado `PENDIENTE` con `FechaVencimiento` superada. Para cada uno cuya diferencia entre la fecha actual y `FechaVencimiento` supere `ConfiguracionComunidad.DiasGraciaMoroso`, el sistema SHALL transicionar el estado a `MOROSO` y enviar una notificación por email al propietario via SendGrid.

#### Scenario: Pago vencido más allá del periodo de gracia marcado como MOROSO
- **WHEN** un `PagoComunidad` tiene `FechaVencimiento = 2026-08-31`, `DiasGraciaMoroso = 5`, y el BackgroundService se ejecuta el 2026-09-06
- **THEN** el sistema SHALL cambiar el estado a `MOROSO` y enviar email de notificación al propietario

#### Scenario: Pago vencido dentro del periodo de gracia no se marca como MOROSO
- **WHEN** un `PagoComunidad` tiene `FechaVencimiento = 2026-08-31`, `DiasGraciaMoroso = 5`, y el BackgroundService se ejecuta el 2026-09-04
- **THEN** el sistema SHALL mantener el estado en `PENDIENTE`

#### Scenario: Pago ya PAGADO no se afecta por el BackgroundService
- **WHEN** un `PagoComunidad` está en estado `PAGADA` con `FechaVencimiento` superada
- **THEN** el sistema SHALL mantener el estado `PAGADA` sin modificarlo
