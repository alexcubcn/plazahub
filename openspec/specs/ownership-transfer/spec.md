# Capability: Ownership Transfer

## Purpose

Transferencia administrativa de la titularidad de una plaza de parking gestionada por el ADMIN. Cubre tanto la venta interna (con `ContactoInteresCompra` previo en la plataforma) como la venta externa (negociación ocurrida fuera de la plataforma). Incluye el onboarding automático del nuevo propietario vía invitación si no tiene cuenta, y la política de conservación del perfil del propietario saliente.

## Requirements

### Requirement: ADMIN puede transferir la titularidad de una plaza a un nuevo propietario

El sistema SHALL permitir al ADMIN ejecutar la transferencia de titularidad de una plaza mediante `POST /api/v1/spots/{id}/transferencia`. El body acepta: `nuevo_propietario_id` (Guid, si el nuevo propietario ya existe en el sistema) o `nuevo_propietario` (objeto con los datos para crear un nuevo `PropietarioProfile`: `nombre_completo`, `nif`, `telefono`, `email`, `iban?`, `direccion?`). Campo opcional: `contacto_interes_id` (Guid, para vincular el contacto de interés que desencadenó la venta). La operación SHALL ser atómica: en una sola transacción reasigna `PlazaParking.PropietarioId`, marca el `AnuncioVenta` activo como `VENDIDA`, y deja el estado de la plaza en `DISPONIBLE`. Si el nuevo propietario no tiene cuenta de usuario, el sistema crea una `InvitacionRegistro` con rol `PROPIETARIO` y envía email de invitación vía SendGrid.

#### Scenario: Transferencia a propietario existente con contacto de interés vinculado

- **WHEN** ADMIN hace `POST /api/v1/spots/{id}/transferencia` con `nuevo_propietario_id` de un `PropietarioProfile` ya existente en el parking y `contacto_interes_id` válido
- **THEN** el sistema reasigna la plaza al nuevo propietario, marca el `AnuncioVenta` activo como `VENDIDA`, cambia el estado de la plaza a `DISPONIBLE`, actualiza el `ContactoInteresCompra` a estado `CONTACTADO` si estaba `PENDIENTE`, y responde HTTP 200 con el estado actualizado de la plaza

#### Scenario: Transferencia externa con datos de nuevo propietario sin cuenta

- **WHEN** ADMIN hace `POST /api/v1/spots/{id}/transferencia` con los datos de un nuevo `PropietarioProfile` cuyo email no tiene usuario registrado, sin `contacto_interes_id`
- **THEN** el sistema crea el `PropietarioProfile`, reasigna la plaza, marca el `AnuncioVenta` activo como `VENDIDA`, cambia el estado de la plaza a `DISPONIBLE`, crea `InvitacionRegistro` con rol `PROPIETARIO`, envía email de invitación al nuevo propietario, y responde HTTP 200

#### Scenario: Plaza no está en estado EN_VENTA

- **WHEN** ADMIN hace `POST /api/v1/spots/{id}/transferencia` sobre una plaza con estado diferente a `EN_VENTA`
- **THEN** el sistema responde HTTP 422 con mensaje en español indicando que la plaza no está en venta

#### Scenario: Nuevo propietario pertenece a otro parking

- **WHEN** ADMIN hace `POST /api/v1/spots/{id}/transferencia` con `nuevo_propietario_id` de un propietario de otro parking
- **THEN** el sistema responde HTTP 422 con mensaje en español

#### Scenario: NIF del nuevo propietario ya existe en el parking

- **WHEN** ADMIN hace `POST /api/v1/spots/{id}/transferencia` con datos de nuevo propietario cuyo `nif` ya existe en el parking
- **THEN** el sistema responde HTTP 422 indicando conflicto de NIF

### Requirement: El propietario saliente mantiene su perfil si tiene otras plazas

El sistema SHALL conservar el `PropietarioProfile` del propietario saliente si todavía tiene otras plazas en el parking tras la transferencia. Si tras la transferencia el propietario saliente queda sin plazas, el sistema NO lo elimina automáticamente: el ADMIN puede eliminarlo manualmente cuando lo considere oportuno (el endpoint `DELETE /api/v1/propietarios/{id}` ya valida que no tenga plazas).

#### Scenario: Propietario saliente conserva otras plazas

- **WHEN** se completa una transferencia y el propietario saliente tiene al menos una plaza más en el parking
- **THEN** el `PropietarioProfile` del propietario saliente permanece sin cambios; las demás plazas siguen asignadas a él

#### Scenario: Propietario saliente queda sin plazas tras la transferencia

- **WHEN** se completa una transferencia y el propietario saliente no tiene más plazas en el parking
- **THEN** el `PropietarioProfile` del propietario saliente permanece en el sistema (no se elimina automáticamente); el ADMIN puede eliminarlo cuando lo decida mediante `DELETE /api/v1/propietarios/{id}`
