# Capability: Rental Contracts

## Purpose

Gestión del ciclo de vida de los contratos de alquiler (`ContratoAlquiler`): creación, consulta, actualización de condiciones y finalización/cancelación. El contrato vincula una `PlazaParking` con un `ApplicationUser` con rol `INQUILINO` y controla automáticamente el estado de la plaza (transición a `ALQUILADA` al crear y a `DISPONIBLE` al finalizar/cancelar).

## Requirements

### Requirement: Creación de contrato de alquiler

El sistema SHALL permitir a ADMIN, PROPIETARIO (de la plaza) y GESTOR (si `delegada_a_gestor = true`) crear un `ContratoAlquiler` mediante `POST /api/v1/contratos`. Campos requeridos: `plaza_id`, `inquilino_id` (FK `ApplicationUser` con rol `INQUILINO` en el mismo parking), `fecha_inicio` (DateTime UTC), `precio_mensual` (decimal > 0). Campos opcionales: `solicitud_id` (FK `SolicitudAlquiler` con estado `APROBADA`, nullable), `fecha_fin` (DateTime UTC, null = contrato indefinido), `notas_internas` (string, max 1000). El contrato incluye el campo `MetodoPagoConfigurado` (string, EFECTIVO|BIZUM_PROPIETARIO|BIZUM_PARKING, default EFECTIVO) que define cómo se espera que el inquilino pague la renta mensual y determina el `Metodo` de cada `PagoAlquiler` creado. Al crear el contrato, el sistema SHALL cambiar el estado de la `PlazaParking` a `ALQUILADA` automáticamente. Solo puede existir un contrato en estado `ACTIVO` por plaza al mismo tiempo.

#### Scenario: PROPIETARIO crea contrato para su plaza DISPONIBLE

- **WHEN** PROPIETARIO hace `POST /api/v1/contratos` con `plaza_id` de una plaza suya en estado `DISPONIBLE`, `inquilino_id` válido y `precio_mensual` válido
- **THEN** el sistema crea el contrato en estado `ACTIVO`, cambia la plaza a `ALQUILADA` y responde HTTP 201

#### Scenario: Contrato vinculado a solicitud aprobada

- **WHEN** ADMIN hace `POST /api/v1/contratos` incluyendo `solicitud_id` de una `SolicitudAlquiler` en estado `APROBADA`
- **THEN** el sistema crea el contrato en estado `ACTIVO` vinculado a esa solicitud y responde HTTP 201

#### Scenario: Plaza no disponible

- **WHEN** se intenta crear un contrato para una plaza en estado distinto de `DISPONIBLE`
- **THEN** el sistema responde HTTP 422 con mensaje en español indicando que la plaza no está disponible para alquilar

#### Scenario: Ya existe un contrato activo para la plaza

- **WHEN** se intenta crear un contrato para una plaza que ya tiene un `ContratoAlquiler` en estado `ACTIVO`
- **THEN** el sistema responde HTTP 422 con mensaje "Esta plaza ya tiene un contrato de alquiler activo"

#### Scenario: GESTOR crea contrato para plaza no delegada

- **WHEN** GESTOR hace `POST /api/v1/contratos` con una plaza cuya `delegada_a_gestor = false`
- **THEN** el sistema responde HTTP 403

#### Scenario: Inquilino pertenece a otro parking

- **WHEN** se especifica un `inquilino_id` de un `ApplicationUser` con `parking_id` distinto al del tenant actual
- **THEN** el sistema responde HTTP 422 con mensaje en español

### Requirement: Consulta de contratos por rol

El sistema SHALL permitir consultar los contratos de alquiler a los roles autorizados. `GET /api/v1/contratos` devuelve la lista filtrada según el rol: ADMIN ve todos los contratos del parking; PROPIETARIO ve solo los contratos de sus plazas; GESTOR ve los contratos de plazas con `delegada_a_gestor = true` (incluyendo el `precio_mensual` para cuadre de caja en garita). `GET /api/v1/contratos/{id}` devuelve el detalle con las mismas restricciones. INQUILINO accede únicamente a su propio contrato activo mediante `GET /api/v1/contratos/mio`.

#### Scenario: ADMIN lista todos los contratos del parking

- **WHEN** ADMIN hace `GET /api/v1/contratos`
- **THEN** el sistema devuelve todos los contratos del parking resuelto por tenant, ordenados por `fecha_inicio` descendente; HTTP 200

#### Scenario: PROPIETARIO ve solo contratos de sus plazas

- **WHEN** PROPIETARIO hace `GET /api/v1/contratos`
- **THEN** el sistema devuelve solo los contratos cuya plaza tiene `propietario_id` que coincide con su `PropietarioProfile`

#### Scenario: GESTOR ve precio del contrato para cuadre de caja

- **WHEN** GESTOR hace `GET /api/v1/contratos/{id}` de una plaza con `delegada_a_gestor = true`
- **THEN** el sistema devuelve el detalle completo incluyendo `precio_mensual`; HTTP 200

#### Scenario: INQUILINO consulta su propio contrato activo

- **WHEN** INQUILINO hace `GET /api/v1/contratos/mio`
- **THEN** el sistema devuelve el contrato en estado `ACTIVO` asociado al `ApplicationUser` autenticado; HTTP 200, o HTTP 404 si no tiene contrato activo

#### Scenario: Contrato no pertenece al parking del tenant

- **WHEN** se intenta acceder a un contrato de otro parking
- **THEN** el sistema responde HTTP 404

### Requirement: Actualización de condiciones del contrato

El sistema SHALL permitir a ADMIN, PROPIETARIO (de la plaza) y GESTOR (si `delegada_a_gestor = true`) actualizar las condiciones de un contrato en estado `ACTIVO` mediante `PATCH /api/v1/contratos/{id}`. Campos actualizables: `precio_mensual`, `fecha_fin`, `notas_internas`. GESTOR solo puede actualizar `precio_mensual` si la plaza tiene `delegada_a_gestor = true`.

#### Scenario: PROPIETARIO actualiza precio mensual

- **WHEN** PROPIETARIO hace `PATCH /api/v1/contratos/{id}` con `{ "precioMensual": 150.00 }` sobre un contrato ACTIVO de su plaza
- **THEN** el sistema actualiza el precio y responde HTTP 200

#### Scenario: Actualizar contrato no activo

- **WHEN** se intenta actualizar un contrato en estado `FINALIZADO` o `CANCELADO`
- **THEN** el sistema responde HTTP 422 con mensaje en español indicando que el contrato no está activo

#### Scenario: GESTOR modifica precio de plaza delegada

- **WHEN** GESTOR hace `PATCH /api/v1/contratos/{id}` con `{ "precioMensual": 140.00 }` y la plaza tiene `delegada_a_gestor = true`
- **THEN** el sistema actualiza el precio y responde HTTP 200

### Requirement: Cambio de método de pago en contrato activo

`PATCH /api/v1/contratos/{id}/metodo-pago` (`[Authorize(Roles = "PROPIETARIO,ADMIN,SUPER_ADMIN")]`) SHALL permitir actualizar `MetodoPagoConfigurado` en un contrato `ACTIVO`. PROPIETARIO solo puede modificar contratos de sus propias plazas. ADMIN puede modificar cualquier contrato del parking. El cambio aplica únicamente a los pagos creados **a partir de ese momento** — los `PagoAlquiler` ya existentes conservan el método con el que fueron creados.

#### Scenario: Propietario cambia de EFECTIVO a BIZUM_PROPIETARIO

- **WHEN** un PROPIETARIO llama a `PATCH /api/v1/contratos/{id}/metodo-pago` con `{ "metodoPagoConfigurado": "BIZUM_PROPIETARIO" }` sobre un contrato de su plaza
- **THEN** el sistema SHALL actualizar `MetodoPagoConfigurado = BIZUM_PROPIETARIO` y devolver HTTP 200

#### Scenario: Admin cambia método en nombre del propietario

- **WHEN** un ADMIN llama a `PATCH /api/v1/contratos/{id}/metodo-pago` con `{ "metodoPagoConfigurado": "BIZUM_PARKING" }`
- **THEN** el sistema SHALL actualizar el campo y devolver HTTP 200

#### Scenario: Propietario no puede cambiar contrato de otra plaza

- **WHEN** un PROPIETARIO llama a `PATCH /api/v1/contratos/{id}/metodo-pago` sobre un contrato cuya plaza pertenece a otro propietario
- **THEN** el sistema SHALL devolver HTTP 403

#### Scenario: Cambio en contrato no activo rechazado

- **WHEN** se llama a `PATCH /api/v1/contratos/{id}/metodo-pago` sobre un contrato con `Estado = FINALIZADO`
- **THEN** el sistema SHALL devolver HTTP 422 indicando que solo se puede modificar contratos activos

#### Scenario: Pagos anteriores no se ven afectados

- **WHEN** un PROPIETARIO cambia `MetodoPagoConfigurado` de `EFECTIVO` a `BIZUM_PROPIETARIO`
- **THEN** los `PagoAlquiler` ya existentes del contrato SHALL conservar su `Metodo = EFECTIVO` original, y solo los nuevos pagos creados después del cambio usarán `BIZUM_PROPIETARIO`

### Requirement: Endpoint para contrato activo del inquilino autenticado
El sistema SHALL exponer `GET /api/v1/inquilino/mi-contrato` que devuelve el contrato activo del inquilino autenticado sin necesidad de conocer el ID del contrato. Si no existe contrato activo, devuelve 404.

#### Scenario: Inquilino obtiene su contrato activo
- **WHEN** el inquilino hace `GET /api/v1/inquilino/mi-contrato`
- **THEN** el sistema devuelve el contrato activo con: id, plazaNumero, planta, propietarioNombre, fechaInicio, fechaFin (nullable), importeMensual, metodoPago, estado

#### Scenario: Sin contrato activo
- **WHEN** el inquilino hace `GET /api/v1/inquilino/mi-contrato` y no tiene contrato activo
- **THEN** el sistema devuelve HTTP 404

### Requirement: Finalización y cancelación del contrato

El sistema SHALL permitir a ADMIN, PROPIETARIO (de la plaza) y GESTOR (si `delegada_a_gestor = true`) finalizar o cancelar un contrato en estado `ACTIVO` mediante `PATCH /api/v1/contratos/{id}/estado`. Transiciones permitidas: `ACTIVO → FINALIZADO` y `ACTIVO → CANCELADO`. Al realizar cualquiera de estas transiciones, el sistema SHALL cambiar automáticamente el estado de la `PlazaParking` a `DISPONIBLE`.

#### Scenario: ADMIN finaliza contrato activo

- **WHEN** ADMIN hace `PATCH /api/v1/contratos/{id}/estado` con `{ "estado": "FINALIZADO" }` y el contrato está `ACTIVO`
- **THEN** el contrato pasa a `FINALIZADO`, la plaza vuelve a `DISPONIBLE` y el sistema responde HTTP 200

#### Scenario: PROPIETARIO cancela contrato activo

- **WHEN** PROPIETARIO hace `PATCH /api/v1/contratos/{id}/estado` con `{ "estado": "CANCELADO" }` y el contrato está `ACTIVO`
- **THEN** el contrato pasa a `CANCELADO`, la plaza vuelve a `DISPONIBLE` y el sistema responde HTTP 200

#### Scenario: Transición inválida desde estado no activo

- **WHEN** se intenta finalizar o cancelar un contrato que ya está en `FINALIZADO` o `CANCELADO`
- **THEN** el sistema responde HTTP 422 con mensaje en español indicando que la transición no está permitida
