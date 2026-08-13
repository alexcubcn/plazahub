# Capability: Spot Sale Listing

## Purpose

Gestión de anuncios de venta de plazas (`AnuncioVenta`). Cubre la creación automática del anuncio al poner una plaza en `EN_VENTA`, la edición del anuncio por el propietario o admin, la cancelación automática al revertir el estado, y el historial de anuncios. El flujo completo de compra (contacto con interesados, transferencia de titularidad) se cubre en el Change 5.

## Requirements

### Requirement: Crear anuncio de venta al poner plaza EN_VENTA

El sistema SHALL crear automáticamente un `AnuncioVenta` cuando una plaza transiciona al estado `EN_VENTA`. El anuncio se crea en el mismo request de cambio de estado (`PATCH /api/v1/spots/{id}/estado`) y requiere los campos del anuncio en el body: `precio_venta` (decimal?, null si no se quiere mostrar), `visibilidad_precio` (`PUBLICO | CONSULTAR`, requerido), `descripcion_venta` (string?). Solo puede existir un `AnuncioVenta` con estado `ACTIVO` por plaza (garantizado por unique index parcial en BD). Si la plaza vuelve a `DISPONIBLE`, el anuncio pasa automáticamente a `CANCELADA`.

#### Scenario: Poner plaza EN_VENTA con precio público

- **WHEN** PROPIETARIO hace `PATCH /api/v1/spots/{id}/estado` con `{ "estado": "EN_VENTA", "precio_venta": 15000, "visibilidad_precio": "PUBLICO" }`
- **THEN** el sistema actualiza el estado de la plaza a `EN_VENTA`, crea `AnuncioVenta` con estado `ACTIVO` y `precio_venta = 15000`; responde HTTP 200 con el estado de la plaza y el anuncio creado

#### Scenario: Poner plaza EN_VENTA sin precio

- **WHEN** PROPIETARIO hace `PATCH /api/v1/spots/{id}/estado` con `{ "estado": "EN_VENTA", "visibilidad_precio": "CONSULTAR" }` sin `precio_venta`
- **THEN** el sistema crea `AnuncioVenta` con `precio_venta = null` y `visibilidad_precio = "CONSULTAR"`; HTTP 200

#### Scenario: Revertir plaza de EN_VENTA a DISPONIBLE

- **WHEN** PROPIETARIO hace `PATCH /api/v1/spots/{id}/estado` con `{ "estado": "DISPONIBLE" }` y la plaza está en `EN_VENTA`
- **THEN** el sistema actualiza el estado de la plaza a `DISPONIBLE` y cambia el `AnuncioVenta` activo a estado `CANCELADA`; HTTP 200

### Requirement: PROPIETARIO puede editar su anuncio de venta

El sistema SHALL permitir al PROPIETARIO (o ADMIN) editar el `AnuncioVenta` activo de una plaza mediante `PUT /api/v1/spots/{id}/anuncio-venta`: `precio_venta`, `visibilidad_precio`, `descripcion_venta`. Solo se puede editar si el anuncio está en estado `ACTIVO`.

#### Scenario: Editar precio del anuncio activo

- **WHEN** PROPIETARIO hace `PUT /api/v1/spots/{id}/anuncio-venta` con nuevo `precio_venta`
- **THEN** el sistema actualiza el `AnuncioVenta` y responde HTTP 200 con el anuncio actualizado

#### Scenario: Editar anuncio cancelado

- **WHEN** se intenta editar un `AnuncioVenta` con estado `CANCELADA` o `VENDIDA`
- **THEN** el sistema responde HTTP 422 con mensaje en español indicando que el anuncio no está activo

### Requirement: Consultar anuncio de venta de una plaza

El sistema SHALL permitir consultar el `AnuncioVenta` activo de una plaza mediante `GET /api/v1/spots/{id}/anuncio-venta`. Si la plaza no tiene anuncio activo, responde HTTP 404. ADMIN, GESTOR y el PROPIETARIO de la plaza pueden consultar todos los campos. El catálogo público (Change 6) consumirá este endpoint con las restricciones de `visibilidad_precio`. El estado `VENDIDA` solo puede ser asignado por el flujo de transferencia de titularidad (`POST /api/v1/spots/{id}/transferencia`); ningún otro endpoint puede producir ese estado.

#### Scenario: Consultar anuncio activo

- **WHEN** ADMIN hace `GET /api/v1/spots/{id}/anuncio-venta` y existe un `AnuncioVenta` con estado `ACTIVO`
- **THEN** el sistema devuelve el anuncio completo; HTTP 200

#### Scenario: Consultar anuncio cuando no hay anuncio activo

- **WHEN** se hace `GET /api/v1/spots/{id}/anuncio-venta` y la plaza no tiene anuncio activo
- **THEN** el sistema responde HTTP 404

#### Scenario: Anuncio en estado VENDIDA tras transferencia

- **WHEN** ADMIN hace `GET /api/v1/spots/{id}/anuncio-venta/historial` después de completar una transferencia de titularidad
- **THEN** el anuncio que estaba `ACTIVO` aparece en el historial con estado `VENDIDA` y la plaza figura en estado `DISPONIBLE` bajo el nuevo propietario

### Requirement: Historial de anuncios de venta

El sistema SHALL conservar el historial de todos los `AnuncioVenta` de una plaza (incluyendo los cancelados y vendidos). El ADMIN puede consultar el historial completo mediante `GET /api/v1/spots/{id}/anuncio-venta/historial`. El PROPIETARIO puede consultar el historial de sus propias plazas.

#### Scenario: Consultar historial de anuncios

- **WHEN** ADMIN hace `GET /api/v1/spots/{id}/anuncio-venta/historial`
- **THEN** el sistema devuelve todos los `AnuncioVenta` de la plaza ordenados por `created_at` descendente; HTTP 200

#### Scenario: Historial vacío

- **WHEN** se consulta el historial de una plaza que nunca ha estado EN_VENTA
- **THEN** el sistema devuelve array vacío; HTTP 200
