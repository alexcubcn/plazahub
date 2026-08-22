# Capability: Owner Profiles

## Purpose

Gestión de perfiles de propietarios (`PropietarioProfile`) dentro de un parking. El perfil desacopla la identidad de negocio (NIF, IBAN, datos de contacto) del usuario de plataforma (`ApplicationUser`), permitiendo que el ADMIN registre a un propietario antes de que éste active su cuenta.

## Requirements

### Requirement: ADMIN puede crear un perfil de propietario

El sistema SHALL permitir al ADMIN crear un `PropietarioProfile` asociado a un parking (resuelto por tenant). El perfil incluye: `nombre_completo` (requerido), `nif` (requerido, único por parking), `telefono` (requerido), `email` (requerido), `iban` (opcional), `direccion` (opcional), `notas` (texto libre, solo visible para ADMIN/GESTOR). Si el email corresponde a un `ApplicationUser` existente, el perfil se vincula directamente (`UserId`). Si no existe usuario con ese email, el sistema crea una `InvitacionRegistro` con rol `PROPIETARIO` y envía el email de invitación vía SendGrid.

#### Scenario: Crear propietario con email sin cuenta previa

- **WHEN** ADMIN hace `POST /api/v1/propietarios` con `email` que no corresponde a ningún `ApplicationUser`
- **THEN** el sistema crea `PropietarioProfile` con `UserId = null`, crea `InvitacionRegistro` con rol `PROPIETARIO` y envía email de invitación; responde HTTP 201 con el perfil creado

#### Scenario: Crear propietario con email de usuario existente

- **WHEN** ADMIN hace `POST /api/v1/propietarios` con `email` que ya tiene `ApplicationUser` con rol `PROPIETARIO`
- **THEN** el sistema crea `PropietarioProfile` con `UserId` vinculado al usuario existente, sin enviar invitación; responde HTTP 201

#### Scenario: NIF duplicado en el mismo parking

- **WHEN** ADMIN hace `POST /api/v1/propietarios` con un `nif` ya existente en el parking
- **THEN** el sistema responde HTTP 422 con mensaje en español indicando que el NIF ya existe en este parking

#### Scenario: Usuario ya tiene perfil de propietario en este parking

- **WHEN** ADMIN hace `POST /api/v1/propietarios` con un `userId` que ya tiene `PropietarioProfile` en el mismo parking
- **THEN** el sistema responde HTTP 409 Conflict con error "El usuario ya tiene perfil de propietario en este parking"

### Requirement: Vinculación automática al activar cuenta por invitación

El sistema SHALL vincular `PropietarioProfile.UserId` al `ApplicationUser` recién creado cuando el propietario activa su cuenta mediante una `InvitacionRegistro` de rol `PROPIETARIO`. La vinculación es automática: el handler de activación de cuenta busca el `PropietarioProfile` del parking cuyo email coincide con el de la invitación.

#### Scenario: Propietario activa cuenta tras invitación

- **WHEN** un propietario invitado completa el registro usando su `InvitacionRegistro`
- **THEN** `PropietarioProfile.UserId` se actualiza con el nuevo `ApplicationUser.Id` y la invitación queda en estado `USADA`

### Requirement: ADMIN puede listar y consultar propietarios del parking

El sistema SHALL permitir al ADMIN obtener la lista de `PropietarioProfile` del parking resuelto por tenant (`GET /api/v1/propietarios`) y consultar el detalle de uno concreto (`GET /api/v1/propietarios/{id}`). Los registros incluyen el número de plazas asociadas y si el propietario tiene cuenta activa.

#### Scenario: Listar propietarios

- **WHEN** ADMIN hace `GET /api/v1/propietarios`
- **THEN** el sistema devuelve la lista de propietarios del parking resuelto por tenant, con `num_plazas` y `tiene_cuenta` (bool) por cada uno; HTTP 200

#### Scenario: Propietario no pertenece al parking del tenant

- **WHEN** ADMIN hace `GET /api/v1/propietarios/{id}` con un `id` que pertenece a otro parking
- **THEN** el sistema responde HTTP 404

### Requirement: PROPIETARIO puede consultar y editar su propio perfil

El sistema SHALL permitir al PROPIETARIO consultar (`GET /api/v1/propietarios/me`) y actualizar (`PUT /api/v1/propietarios/me`) sus propios datos de contacto: `telefono`, `iban`, `direccion`. El `nombre_completo` y el `nif` solo son editables por ADMIN. Las `notas` no son visibles ni editables por el PROPIETARIO.

#### Scenario: Propietario consulta su perfil

- **WHEN** PROPIETARIO hace `GET /api/v1/propietarios/me`
- **THEN** el sistema devuelve su `PropietarioProfile` sin el campo `notas`; HTTP 200

#### Scenario: Propietario sin perfil registrado

- **WHEN** PROPIETARIO hace `GET /api/v1/propietarios/me` y no existe `PropietarioProfile` vinculado a su `UserId`
- **THEN** el sistema responde HTTP 404

#### Scenario: Propietario actualiza su teléfono

- **WHEN** PROPIETARIO hace `PUT /api/v1/propietarios/me` con nuevo `telefono`
- **THEN** el sistema actualiza `PropietarioProfile.telefono` y responde HTTP 200 con el perfil actualizado

#### Scenario: Propietario intenta editar NIF

- **WHEN** PROPIETARIO hace `PUT /api/v1/propietarios/me` incluyendo el campo `nif`
- **THEN** el sistema ignora el campo `nif` y actualiza únicamente los campos permitidos; responde HTTP 200

### Requirement: ADMIN asigna y reasigna plazas a propietarios

El sistema SHALL permitir al ADMIN asignar una `PlazaParking` a un `PropietarioProfile` del mismo parking (`PATCH /api/v1/spots/{id}/owner`) y reasignarla a otro propietario distinto. Una plaza tiene como máximo un propietario en todo momento; el ADMIN puede dejarla sin propietario (propiedad del parking).

#### Scenario: ADMIN asigna una plaza a un propietario

- **WHEN** ADMIN hace `PATCH /api/v1/spots/{id}/owner` con `{ "ownerId": "<uuid>" }`
- **THEN** la plaza queda vinculada al propietario y aparece en el listado de plazas del propietario; HTTP 200

#### Scenario: ADMIN reasigna una plaza a otro propietario

- **WHEN** ADMIN hace `PATCH /api/v1/spots/{id}/owner` con un `ownerId` distinto al actual
- **THEN** la plaza cambia de propietario; el propietario anterior deja de verla en su portal

#### Scenario: ADMIN asigna plaza a propietario de otro parking

- **WHEN** ADMIN hace `PATCH /api/v1/spots/{id}/owner` con un `ownerId` perteneciente a otro parking
- **THEN** el sistema responde HTTP 422 con mensaje en español

### Requirement: ADMIN puede editar y eliminar un perfil de propietario

El sistema SHALL permitir al ADMIN editar todos los campos de un `PropietarioProfile` (`PUT /api/v1/propietarios/{id}`) y eliminarlo (`DELETE /api/v1/propietarios/{id}`) siempre que no tenga plazas asociadas. Si tiene plazas, el sistema rechaza la eliminación con HTTP 422.

#### Scenario: Eliminar propietario sin plazas

- **WHEN** ADMIN hace `DELETE /api/v1/propietarios/{id}` y el propietario no tiene plazas
- **THEN** el sistema elimina el `PropietarioProfile` y responde HTTP 204

#### Scenario: Eliminar propietario con plazas

- **WHEN** ADMIN hace `DELETE /api/v1/propietarios/{id}` y el propietario tiene plazas asociadas
- **THEN** el sistema responde HTTP 422 con mensaje en español indicando que el propietario tiene plazas activas
