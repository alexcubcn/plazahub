## MODIFIED Requirements

### Requirement: Estados de plaza con transiciones controladas

El sistema SHALL mantener el estado de cada `PlazaParking` dentro de los valores permitidos (`DISPONIBLE | EN_VENTA | ALQUILADA | USO_PROPIO | OCUPADA_FLEX | MANTENIMIENTO`) y rechazar transiciones no válidas. Las transiciones permitidas son:

- `DISPONIBLE` → `EN_VENTA` (PROPIETARIO o ADMIN)
- `EN_VENTA` → `DISPONIBLE` (PROPIETARIO o ADMIN, equivale a cancelar el anuncio)
- `DISPONIBLE | EN_VENTA` → `MANTENIMIENTO` (ADMIN)
- `MANTENIMIENTO` → `DISPONIBLE` (ADMIN)
- `DISPONIBLE` → `USO_PROPIO` (PROPIETARIO o ADMIN)
- `USO_PROPIO` → `DISPONIBLE` (PROPIETARIO o ADMIN)
- `DISPONIBLE` → `ALQUILADA` **solo el sistema**, al crear un `ContratoAlquiler` activo (Change 8)
- `ALQUILADA` → `DISPONIBLE` **solo el sistema**, al finalizar o cancelar el `ContratoAlquiler` activo (Change 8)
- Transiciones `OCUPADA_FLEX` las gestiona el sistema internamente (Change 12).

El endpoint de cambio de estado manual SHALL ser `PATCH /api/v1/spots/{id}/estado` con body `{ "estado": "<nuevo_estado>" }`. Las transiciones `DISPONIBLE → ALQUILADA` y `ALQUILADA → DISPONIBLE` NO están disponibles en ese endpoint y deben rechazarse con HTTP 422.

#### Scenario: Transición válida DISPONIBLE → EN_VENTA

- **WHEN** PROPIETARIO hace `PATCH /api/v1/spots/{id}/estado` con `{ "estado": "EN_VENTA" }` y la plaza está en `DISPONIBLE`
- **THEN** el sistema actualiza el estado a `EN_VENTA` y responde HTTP 200

#### Scenario: Transición inválida EN_VENTA → USO_PROPIO

- **WHEN** se intenta cambiar el estado de `EN_VENTA` a `USO_PROPIO`
- **THEN** el sistema responde HTTP 422 con mensaje en español indicando que la transición no está permitida

#### Scenario: No se puede poner EN_VENTA una plaza ALQUILADA

- **WHEN** se intenta cambiar el estado de una plaza `ALQUILADA` a `EN_VENTA`
- **THEN** el sistema responde HTTP 422 con mensaje en español "No se puede poner en venta una plaza con contrato de alquiler activo"

#### Scenario: Transición DISPONIBLE → EN_VENTA crea AnuncioVenta automáticamente

- **WHEN** ADMIN o PROPIETARIO hace `PATCH /api/v1/spots/{id}/estado` con `{ "estado": "EN_VENTA" }`
- **THEN** el sistema actualiza el estado a `EN_VENTA` y crea un `AnuncioVenta` en estado `ACTIVO` asociado a la plaza; HTTP 200

#### Scenario: Intento manual de cambiar plaza a ALQUILADA

- **WHEN** cualquier usuario hace `PATCH /api/v1/spots/{id}/estado` con `{ "estado": "ALQUILADA" }`
- **THEN** el sistema responde HTTP 422 con mensaje en español indicando que ese estado solo lo gestiona el sistema al crear un contrato de alquiler
