# Capability: Rental Payments

## Purpose

Control de pagos mensuales de alquiler (`PagoAlquiler`): creación, transiciones de estado según el método de pago configurado en el contrato, y generación de recibos PDF. Soporta tres métodos: EFECTIVO (flujo en garita), BIZUM_PROPIETARIO (inquilino paga directamente al propietario) y BIZUM_PARKING (inquilino paga a cuenta gestionada por el parking).

## Requirements

### Requirement: Creación de pago mensual
El sistema SHALL permitir a ADMIN, SUPER_ADMIN, GESTOR (si la plaza está delegada) y PROPIETARIO (de la plaza) crear un `PagoAlquiler` mediante `POST /api/v1/pagos`. Campos requeridos: `contratoId` (Guid), `periodo` (string "YYYY-MM"). Campos opcionales: `notas` (string?, maxlength 1000). El campo `Metodo` del pago SHALL heredarse automáticamente de `ContratoAlquiler.MetodoPagoConfigurado` en el momento de creación — el caller no lo elige. El sistema SHALL validar que el `ContratoAlquiler` existe, está `ACTIVO` y pertenece al parking del tenant. Solo puede existir un `PagoAlquiler` por `(contratoId, periodo)` — intentar crear un duplicado SHALL devolver HTTP 422. El pago se crea con `Estado = PENDIENTE`.

#### Scenario: Creación exitosa de pago — método heredado del contrato
- **WHEN** un ADMIN llama a `POST /api/v1/pagos` con un contratoId ACTIVO con `MetodoPagoConfigurado = EFECTIVO` y periodo "2026-08"
- **THEN** el sistema SHALL crear el pago con `Metodo = EFECTIVO`, `Estado = PENDIENTE` y devolver HTTP 201

#### Scenario: Duplicado de periodo rechazado
- **WHEN** ya existe un `PagoAlquiler` para el mismo contratoId y periodo "2026-08"
- **THEN** `POST /api/v1/pagos` SHALL devolver HTTP 422 indicando que ya existe un pago para ese período

#### Scenario: Contrato no activo rechazado
- **WHEN** el `contratoId` corresponde a un `ContratoAlquiler` con `Estado = FINALIZADO`
- **THEN** `POST /api/v1/pagos` SHALL devolver HTTP 422 indicando que el contrato no está activo

#### Scenario: GESTOR crea pago en plaza no delegada
- **WHEN** un GESTOR llama a `POST /api/v1/pagos` para una plaza con `delegada_a_gestor = false`
- **THEN** el sistema SHALL devolver HTTP 403

### Requirement: Flujo de estado — método EFECTIVO
Los pagos con `Metodo = EFECTIVO` SHALL seguir la máquina de estados `PENDIENTE → EN_GARITA → ENTREGADO_PROPIETARIO` mediante `PATCH /api/v1/pagos/{id}/estado` (`[Authorize(Roles = "ADMIN,SUPER_ADMIN,GESTOR")]`). Al llegar a `ENTREGADO_PROPIETARIO` el sistema SHALL registrar `FechaPago = UTC now`. No se permiten transiciones inversas ni saltar estados.

#### Scenario: Gestor marca pago como recibido en garita
- **WHEN** un GESTOR llama a `PATCH /api/v1/pagos/{id}/estado` con `{ "estado": "EN_GARITA" }` sobre un pago EFECTIVO en PENDIENTE
- **THEN** el sistema SHALL actualizar el estado a `EN_GARITA` y devolver HTTP 200

#### Scenario: Gestor entrega efectivo al propietario
- **WHEN** un GESTOR llama a `PATCH /api/v1/pagos/{id}/estado` con `{ "estado": "ENTREGADO_PROPIETARIO" }` sobre un pago EN_GARITA
- **THEN** el sistema SHALL actualizar el estado a `ENTREGADO_PROPIETARIO`, registrar `FechaPago = UTC now` y devolver HTTP 200

#### Scenario: Transición inválida en flujo EFECTIVO
- **WHEN** se intenta transicionar un pago EFECTIVO directamente de PENDIENTE a ENTREGADO_PROPIETARIO
- **THEN** el sistema SHALL devolver HTTP 422 indicando que la transición no está permitida

### Requirement: Flujo de estado — método BIZUM_PROPIETARIO
Los pagos con `Metodo = BIZUM_PROPIETARIO` (el Bizum va al número personal del propietario) SHALL seguir la máquina de estados `PENDIENTE → NOTIFICADO_POR_INQUILINO → CONFIRMADO`. El INQUILINO puede transicionar a `NOTIFICADO_POR_INQUILINO`. El PROPIETARIO de la plaza y el ADMIN/SUPER_ADMIN pueden transicionar a `CONFIRMADO`. El GESTOR solo puede consultar (lectura). Al llegar a `CONFIRMADO` el sistema SHALL registrar `FechaPago = UTC now`.

#### Scenario: Inquilino notifica envío de Bizum al propietario
- **WHEN** un INQUILINO llama a `PATCH /api/v1/pagos/{id}/estado` con `{ "estado": "NOTIFICADO_POR_INQUILINO" }` sobre su pago BIZUM_PROPIETARIO en PENDIENTE
- **THEN** el sistema SHALL actualizar el estado a `NOTIFICADO_POR_INQUILINO` y devolver HTTP 200

#### Scenario: Propietario confirma que recibió el Bizum
- **WHEN** el PROPIETARIO de la plaza llama a `PATCH /api/v1/pagos/{id}/estado` con `{ "estado": "CONFIRMADO" }` sobre un pago NOTIFICADO_POR_INQUILINO
- **THEN** el sistema SHALL actualizar el estado a `CONFIRMADO`, registrar `FechaPago = UTC now` y devolver HTTP 200

#### Scenario: Gestor no puede confirmar un pago BIZUM_PROPIETARIO
- **WHEN** un GESTOR llama a `PATCH /api/v1/pagos/{id}/estado` con `{ "estado": "CONFIRMADO" }` sobre un pago BIZUM_PROPIETARIO
- **THEN** el sistema SHALL devolver HTTP 403

#### Scenario: Propietario de otra plaza no puede confirmar
- **WHEN** un PROPIETARIO llama a `PATCH /api/v1/pagos/{id}/estado` sobre un pago cuya plaza pertenece a otro propietario
- **THEN** el sistema SHALL devolver HTTP 403

### Requirement: Flujo de estado — método BIZUM_PARKING
Los pagos con `Metodo = BIZUM_PARKING` (el Bizum va a un número gestionado por el parking) SHALL seguir la máquina de estados `PENDIENTE → NOTIFICADO_POR_INQUILINO → CONFIRMADO`. El INQUILINO puede transicionar a `NOTIFICADO_POR_INQUILINO`. ADMIN, SUPER_ADMIN y GESTOR pueden transicionar a `CONFIRMADO`. El PROPIETARIO solo puede consultar (lectura). Al llegar a `CONFIRMADO` el sistema SHALL registrar `FechaPago = UTC now`.

#### Scenario: Inquilino notifica envío de Bizum al parking
- **WHEN** un INQUILINO llama a `PATCH /api/v1/pagos/{id}/estado` con `{ "estado": "NOTIFICADO_POR_INQUILINO" }` sobre su pago BIZUM_PARKING en PENDIENTE
- **THEN** el sistema SHALL actualizar el estado a `NOTIFICADO_POR_INQUILINO` y devolver HTTP 200

#### Scenario: Gestor confirma Bizum recibido en cuenta del parking
- **WHEN** un GESTOR llama a `PATCH /api/v1/pagos/{id}/estado` con `{ "estado": "CONFIRMADO" }` sobre un pago BIZUM_PARKING en NOTIFICADO_POR_INQUILINO
- **THEN** el sistema SHALL actualizar el estado a `CONFIRMADO`, registrar `FechaPago = UTC now` y devolver HTTP 200

#### Scenario: Propietario no puede confirmar un pago BIZUM_PARKING
- **WHEN** un PROPIETARIO llama a `PATCH /api/v1/pagos/{id}/estado` con `{ "estado": "CONFIRMADO" }` sobre un pago BIZUM_PARKING
- **THEN** el sistema SHALL devolver HTTP 403

#### Scenario: Método incorrecto rechaza estado EN_GARITA
- **WHEN** se intenta aplicar `{ "estado": "EN_GARITA" }` a un pago con `Metodo = BIZUM_PROPIETARIO` o `BIZUM_PARKING`
- **THEN** el sistema SHALL devolver HTTP 422 indicando que ese estado no es válido para el método de pago

### Requirement: Consulta de pagos por rol
`GET /api/v1/pagos` (`[Authorize]`) SHALL devolver los pagos del parking filtrados según el rol del usuario autenticado. ADMIN/SUPER_ADMIN ven todos los pagos del parking. PROPIETARIO ve solo los pagos de sus plazas. GESTOR ve los pagos de plazas con `delegada_a_gestor = true`. INQUILINO ve únicamente sus propios pagos. Parámetros opcionales: `contratoId`, `estado`, `periodo` (YYYY-MM), `metodo`. Orden: `periodo` DESC, `CreatedAt` DESC.

#### Scenario: ADMIN lista todos los pagos del parking
- **WHEN** un ADMIN llama a `GET /api/v1/pagos`
- **THEN** el sistema SHALL devolver todos los pagos del parking ordenados por periodo DESC

#### Scenario: INQUILINO solo ve sus pagos
- **WHEN** un INQUILINO llama a `GET /api/v1/pagos`
- **THEN** el sistema SHALL devolver únicamente los pagos cuyo `InquilinoId` coincide con el userId del INQUILINO autenticado

#### Scenario: Filtro por metodo
- **WHEN** se llama a `GET /api/v1/pagos?metodo=BIZUM_PROPIETARIO`
- **THEN** el sistema SHALL devolver únicamente los pagos con `Metodo = BIZUM_PROPIETARIO`

### Requirement: Detalle de un pago
`GET /api/v1/pagos/{id}` (`[Authorize]`) SHALL devolver el detalle del pago aplicando las mismas restricciones de acceso por rol que el listado. HTTP 404 si no existe o el usuario no tiene acceso.

#### Scenario: INQUILINO consulta su propio pago
- **WHEN** un INQUILINO llama a `GET /api/v1/pagos/{id}` sobre un pago que le pertenece
- **THEN** el sistema SHALL devolver HTTP 200 con el detalle completo del pago

#### Scenario: INQUILINO intenta ver pago de otro inquilino
- **WHEN** un INQUILINO llama a `GET /api/v1/pagos/{id}` sobre un pago de otro inquilino
- **THEN** el sistema SHALL devolver HTTP 404

### Requirement: Recibo PDF de pago
`GET /api/v1/pagos/{id}/recibo` (`[Authorize]`) SHALL generar y devolver un recibo PDF del pago. El recibo solo está disponible para pagos en estados `EN_GARITA`, `ENTREGADO_PROPIETARIO` o `CONFIRMADO`; para pagos `PENDIENTE` o `NOTIFICADO_POR_INQUILINO` SHALL devolver HTTP 422. El PDF SHALL incluir: nombre del parking, número de plaza, nombre del inquilino, período, monto, método de pago, fecha de pago, estado, y número de referencia (Id del pago). Las mismas restricciones de acceso por rol que el detalle aplican.

#### Scenario: Descarga de recibo para pago confirmado
- **WHEN** un INQUILINO llama a `GET /api/v1/pagos/{id}/recibo` sobre un pago `CONFIRMADO`
- **THEN** el sistema SHALL devolver HTTP 200 con `Content-Type: application/pdf` y el recibo generado

#### Scenario: Recibo no disponible para pago pendiente
- **WHEN** se llama a `GET /api/v1/pagos/{id}/recibo` sobre un pago `PENDIENTE`
- **THEN** el sistema SHALL devolver HTTP 422 indicando que el recibo solo está disponible para pagos procesados

### Requirement: Visita previa indicativa antes de marcar EN_GARITA
El sistema SHALL permitir que una `VisitaGarita` referencia opcionalmente un `PagoAlquiler` concreto (campo `pago_alquiler_id` nullable en `VisitaGarita`). Esto permite al Gestor correlacionar qué pago se cobró en cada visita, pero no es obligatorio.

#### Scenario: Inquilino asocia su visita a un pago pendiente
- **WHEN** un Inquilino crea una `VisitaGarita` e incluye el campo `pago_alquiler_id` con el Id de su pago PENDIENTE
- **THEN** el sistema SHALL crear la visita con la referencia al pago y devolver 201

#### Scenario: Inquilino crea visita sin asociar un pago
- **WHEN** un Inquilino crea una `VisitaGarita` sin el campo `pago_alquiler_id`
- **THEN** el sistema SHALL crear la visita igualmente; la asociación al pago es opcional

#### Scenario: Gestor ve visitas con pagos referenciados al cobrar
- **WHEN** un Gestor consulta `GET /api/v1/garita/visitas?fecha={hoy}` y una visita tiene `pago_alquiler_id` no nulo
- **THEN** la respuesta SHALL incluir el estado actual del `PagoAlquiler` referenciado y el importe del contrato, para facilitar la verificación del efectivo recibido
